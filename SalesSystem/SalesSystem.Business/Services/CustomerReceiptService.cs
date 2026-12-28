using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class CustomerReceiptService : ICustomerReceiptService
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ILogger<CustomerReceiptService> _logger;

    public CustomerReceiptService(
        IUnitOfWork uow,
        IDocumentSequenceService sequenceService,
        ILogger<CustomerReceiptService> logger)
    {
        _uow = uow;
        _sequenceService = sequenceService;
        _logger = logger;
    }

    public async Task<Result<List<CustomerReceiptDto>>> GetAllAsync(CancellationToken ct)
    {
        try
        {
            var receipts = await _uow.CustomerReceipts.ToListAsync(ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
            // G8-F1a: أسماء العملاء/الصناديق تُقرأ عبر IgnoreQueryFilters (المعطّل يبقى باسمه)
            var customerNames = await GetCustomerNamesAsync(receipts.Select(r => r.CustomerId), ct);
            var cashBoxNames = await GetCashBoxNamesAsync(receipts.Select(r => r.CashBoxId), ct);
            var dtos = receipts.Select(r => MapToDto(
                r,
                ResolveName(customerNames, r.CustomerId, r.Customer?.Name),
                ResolveName(cashBoxNames, r.CashBoxId, r.CashBox?.Name))).ToList();
            return Result<List<CustomerReceiptDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer receipts");
            return Result<List<CustomerReceiptDto>>.Failure("حدث خطأ أثناء استرجاع قائمة سندات القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        try
        {
            var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                r => r.Id == id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
            if (receipt == null)
                return Result<CustomerReceiptDto>.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

            return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(receipt, null, ct));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer receipt {Id}", id);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء استرجاع بيانات سند القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> CreateAsync(CreateCustomerReceiptRequest request, int userId, CancellationToken ct)
    {
        try
        {
            if (request.CustomerId <= 0)
                return Result<CustomerReceiptDto>.Failure("العميل مطلوب.", ErrorCodes.ValidationError);
            if (request.CashBoxId <= 0)
                return Result<CustomerReceiptDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);

            var customerExists = await _uow.Customers.AnyAsync(c => c.Id == request.CustomerId, ct);
            if (!customerExists)
                return Result<CustomerReceiptDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);
            var cashBoxExists = await _uow.CashBoxes.AnyAsync(b => b.Id == request.CashBoxId, ct);
            if (!cashBoxExists)
                return Result<CustomerReceiptDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                return Result<CustomerReceiptDto>.Failure("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);
            var thirdPartyError = ValidateThirdPartyRequest(request.ThirdPartyKind);
            if (thirdPartyError.Error is not null)
                return Result<CustomerReceiptDto>.Failure(thirdPartyError.Error, thirdPartyError.ErrorCode);

            return await _uow.ExecuteTransactionAsync<Result<CustomerReceiptDto>>(async () =>
            {
                // D-08: reserve the document number inside the save transaction (saved atomically with the receipt)
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.CustomerReceipt, request.ReceiptNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<CustomerReceiptDto>.Failure(seqResult.Error ?? "فشل في توليد رقم السند");

                var receiptNo = seqResult.Value;

                var duplicateNo = await _uow.CustomerReceipts.AnyAsync(r => r.ReceiptNo == receiptNo, ct);
                if (duplicateNo)
                    return Result<CustomerReceiptDto>.Failure("رقم السند مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                var receipt = CustomerReceipt.Create(
                    receiptNo,
                    request.ReceiptDate ?? DateTime.Today,
                    request.CustomerId,
                    request.CashBoxId,
                    request.Amount,
                    paymentMethod: (PaymentMethod)request.PaymentMethod,
                    notes: request.Notes,
                    thirdPartyId: request.ThirdPartyId,
                    thirdPartyKind: request.ThirdPartyKind);

                await _uow.CustomerReceipts.AddAsync(receipt, ct);
                await _uow.SaveChangesAsync(ct);

                var loaded = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receipt.Id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");

                _logger.LogInformation("Customer receipt created (No: {ReceiptNo}, ID: {Id}) by User {UserId}",
                    receipt.ReceiptNo, receipt.Id, userId);
                return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(loaded ?? receipt, null, ct));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating customer receipt: {Message}", ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer receipt");
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء إنشاء سند القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> CreateDraftWithApplicationAsync(
        CreateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId, CancellationToken ct)
    {
        try
        {
            if (request.CustomerId <= 0)
                return Result<CustomerReceiptDto>.Failure("العميل مطلوب.", ErrorCodes.ValidationError);
            if (request.CashBoxId <= 0)
                return Result<CustomerReceiptDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);

            var customerExists = await _uow.Customers.AnyAsync(c => c.Id == request.CustomerId, ct);
            if (!customerExists)
                return Result<CustomerReceiptDto>.Failure("العميل غير موجود", ErrorCodes.NotFound);
            var cashBoxExists = await _uow.CashBoxes.AnyAsync(b => b.Id == request.CashBoxId, ct);
            if (!cashBoxExists)
                return Result<CustomerReceiptDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                return Result<CustomerReceiptDto>.Failure("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);
            var thirdPartyError = ValidateThirdPartyRequest(request.ThirdPartyKind);
            if (thirdPartyError.Error is not null)
                return Result<CustomerReceiptDto>.Failure(thirdPartyError.Error, thirdPartyError.ErrorCode);

            // TASK-084 — Major #3: السند + تخصيصه في معاملة واحدة (RULE-N213: أي Failure يتراجع بالكامل
            // فلا يبقى سند ملغى برقم مستهلك إن فشل التحقق من التخصيص)
            return await _uow.ExecuteTransactionAsync<Result<CustomerReceiptDto>>(async () =>
            {
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.CustomerReceipt, request.ReceiptNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<CustomerReceiptDto>.Failure(seqResult.Error ?? "فشل في توليد رقم السند");

                var receiptNo = seqResult.Value;

                var duplicateNo = await _uow.CustomerReceipts.AnyAsync(r => r.ReceiptNo == receiptNo, ct);
                if (duplicateNo)
                    return Result<CustomerReceiptDto>.Failure("رقم السند مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                var receipt = CustomerReceipt.Create(
                    receiptNo,
                    request.ReceiptDate ?? DateTime.Today,
                    request.CustomerId,
                    request.CashBoxId,
                    request.Amount,
                    paymentMethod: (PaymentMethod)request.PaymentMethod,
                    notes: request.Notes,
                    thirdPartyId: request.ThirdPartyId,
                    thirdPartyKind: request.ThirdPartyKind);

                await _uow.CustomerReceipts.AddAsync(receipt, ct);
                await _uow.SaveChangesAsync(ct);

                if (linkedInvoiceId is int invoiceId)
                {
                    var amountToApply = applicationAmount ?? request.Amount;
                    var validation = await ValidateApplicationAsync(
                        receipt, invoiceId, amountToApply, request.Amount, otherAllocatedTotal: 0m,
                        Array.Empty<int>(), ct);
                    if (validation.Error is not null)
                        return Result<CustomerReceiptDto>.Failure(validation.Error, validation.ErrorCode);

                    var application = CustomerReceiptApplication.Create(receipt.Id, invoiceId, amountToApply);
                    receipt.AddApplication(application);
                    await _uow.SaveChangesAsync(ct);
                }

                var loaded = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receipt.Id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");

                _logger.LogInformation(
                    "Customer receipt created (No: {ReceiptNo}, ID: {Id}, LinkedInvoice: {InvoiceId}) by User {UserId}",
                    receipt.ReceiptNo, receipt.Id, linkedInvoiceId, userId);
                return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(loaded ?? receipt, null, ct));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating customer receipt: {Message}", ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating customer receipt");
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء إنشاء سند القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> UpdateDraftWithApplicationAsync(
        int receiptId, UpdateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId, CancellationToken ct)
    {
        try
        {
            // TASK-084 — Major #3: تحديث السند + إدارة تخصيصه في معاملة واحدة (RULE-N213):
            // إن رُفض أي جزء تُترك الحالة كما كانت بلا تعديل جزئي ولا تعويض يدوي.
            return await _uow.ExecuteTransactionAsync<Result<CustomerReceiptDto>>(async () =>
            {
                var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receiptId, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
                if (receipt == null)
                    return Result<CustomerReceiptDto>.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

                // Only drafts can be updated — posted receipts are reversed by a reversal document (G8)
                if (receipt.Status != InvoiceStatus.Draft)
                {
                    _logger.LogWarning(
                        "Attempt to update posted/cancelled customer receipt {Id} (Status: {Status}) by User {UserId}",
                        receiptId, receipt.Status, userId);
                    return Result<CustomerReceiptDto>.Failure(
                        "لا يمكن تعديل سند قبض مرحّل أو ملغى — السند المرحّل يُعكس بمستند عكس",
                        ErrorCodes.InvalidOperation);
                }

                if (request.CashBoxId <= 0)
                    return Result<CustomerReceiptDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);
                var cashBoxExists = await _uow.CashBoxes.AnyAsync(b => b.Id == request.CashBoxId, ct);
                if (!cashBoxExists)
                    return Result<CustomerReceiptDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
                if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                    return Result<CustomerReceiptDto>.Failure("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);
                var thirdPartyError = ValidateThirdPartyRequest(request.ThirdPartyKind);
                if (thirdPartyError.Error is not null)
                    return Result<CustomerReceiptDto>.Failure(thirdPartyError.Error, thirdPartyError.ErrorCode);

                var existingApplications = receipt.Applications.ToList();

                // ─── 1) التحقق الكامل من التخصيص الهدف قبل أي كتابة ───
                bool keepExistingApplication = false;
                if (linkedInvoiceId is int targetInvoiceId)
                {
                    var amountToApply = applicationAmount ?? request.Amount;

                    // الحالة المستقرة: تخصيص واحد قائم على نفس الفاتورة بنفس المبلغ ⇒ لا حذف ولا إضافة
                    keepExistingApplication = existingApplications.Count == 1
                        && existingApplications[0].SalesInvoiceId == targetInvoiceId
                        && existingApplications[0].AppliedAmount == amountToApply;

                    IReadOnlyCollection<int> excludedIds = keepExistingApplication
                        ? new[] { existingApplications[0].Id }
                        : existingApplications.Select(a => a.Id).ToArray();

                    var validation = await ValidateApplicationAsync(
                        receipt, targetInvoiceId, amountToApply, request.Amount, otherAllocatedTotal: 0m,
                        excludedIds, ct);
                    if (validation.Error is not null)
                        return Result<CustomerReceiptDto>.Failure(validation.Error, validation.ErrorCode);
                }

                // ─── 2) إزالة التخصيص القديم أولاً حتى لا يرفض حارس «إجمالي التخصيص > مبلغ السند» ───
                if (!keepExistingApplication && existingApplications.Count > 0)
                {
                    _uow.CustomerReceiptApplications.DeleteRange(existingApplications);
                    await _uow.SaveChangesAsync(ct);
                }

                // ─── 3) تحديث السند — القيم المرسلة كما هي (null يمسح الطرف الثالث، كسندات القبض/الصرف) ───
                receipt.Update(
                    request.CashBoxId,
                    request.Amount,
                    request.Notes,
                    (PaymentMethod)request.PaymentMethod,
                    request.ThirdPartyId,
                    request.ThirdPartyKind);

                if (linkedInvoiceId is int targetId && !keepExistingApplication)
                {
                    var replacement = CustomerReceiptApplication.Create(
                        receiptId, targetId, applicationAmount ?? request.Amount);
                    await _uow.CustomerReceiptApplications.AddAsync(replacement, ct);
                }

                await _uow.SaveChangesAsync(ct);

                var updated = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receiptId, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
                var applications = await _uow.CustomerReceiptApplications.ToListAsync(
                    a => a.CustomerReceiptId == receiptId, null, ct, false, "SalesInvoice");

                _logger.LogInformation(
                    "Customer receipt {Id} updated (LinkedInvoice: {InvoiceId}) by User {UserId}",
                    receiptId, linkedInvoiceId, userId);
                return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(updated ?? receipt, applications, ct));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating customer receipt {Id}: {Message}", receiptId, ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating customer receipt {Id}", receiptId);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء تحديث سند القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> UpdateAsync(int id, UpdateCustomerReceiptRequest request, int userId, CancellationToken ct)
    {
        try
        {
            var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                r => r.Id == id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
            if (receipt == null)
                return Result<CustomerReceiptDto>.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

            // Only drafts can be updated — posted receipts are reversed by a reversal document (G8)
            if (receipt.Status != InvoiceStatus.Draft)
            {
                _logger.LogWarning(
                    "Attempt to update posted/cancelled customer receipt {Id} (Status: {Status}) by User {UserId}",
                    id, receipt.Status, userId);
                return Result<CustomerReceiptDto>.Failure(
                    "لا يمكن تعديل سند قبض مرحّل أو ملغى — السند المرحّل يُعكس بمستند عكس",
                    ErrorCodes.InvalidOperation);
            }

            if (request.CashBoxId <= 0)
                return Result<CustomerReceiptDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);
            var cashBoxExists = await _uow.CashBoxes.AnyAsync(b => b.Id == request.CashBoxId, ct);
            if (!cashBoxExists)
                return Result<CustomerReceiptDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                return Result<CustomerReceiptDto>.Failure("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);
            var thirdPartyError = ValidateThirdPartyRequest(request.ThirdPartyKind);
            if (thirdPartyError.Error is not null)
                return Result<CustomerReceiptDto>.Failure(thirdPartyError.Error, thirdPartyError.ErrorCode);

            // مجموع تخصيصات السند القائمة لا يتجاوز المبلغ الجديد — رفض واضح عند التعديل (نفس نص الكيان والـMock — RULE-N167)
            var allocatedTotal = receipt.Applications?.Sum(a => a.AppliedAmount) ?? 0m;
            if (allocatedTotal > request.Amount)
                return Result<CustomerReceiptDto>.Failure(
                    "إجمالي التخصيص أكبر من مبلغ السند", ErrorCodes.ValidationError);

            receipt.Update(
                request.CashBoxId,
                request.Amount,
                request.Notes,
                (PaymentMethod)request.PaymentMethod,
                request.ThirdPartyId,
                request.ThirdPartyKind);

            await _uow.SaveChangesAsync(ct);

            var updated = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                r => r.Id == id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");

            _logger.LogInformation("Customer receipt {Id} updated by User {UserId}", id, userId);
            return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(updated ?? receipt, null, ct));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating customer receipt {Id}: {Message}", id, ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating customer receipt {Id}", id);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء تحديث سند القبض");
        }
    }

    public async Task<Result> PostAsync(int id, int userId, CancellationToken ct)
    {
        try
        {
            var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                r => r.Id == id, ct, "Applications", "Customer");
            if (receipt == null)
                return Result.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                if (receipt.Applications.Sum(a => a.AppliedAmount) > receipt.Amount)
                    return Result.Failure("إجمالي التخصيص أكبر من مبلغ السند", ErrorCodes.ValidationError);

                receipt.Post();

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Customer receipt {Id} posted by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation posting customer receipt {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error posting customer receipt {Id}", id);
            return Result.Failure("حدث خطأ أثناء ترحيل سند القبض");
        }
    }

    public async Task<Result> CancelAsync(int id, int userId, CancellationToken ct)
    {
        try
        {
            // G8-07: الحارس المبكر قبل المعاملة — قراءة شاملة (IgnoreFilters) كي يُرى السند الملغى
            var receipt = await _uow.CustomerReceipts.FirstOrDefaultIgnoreFiltersAsync(
                r => r.Id == id, ct, "Customer");
            if (receipt == null)
                return Result.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

            // G8-07: نفس نص CustomerReceipt.Cancel() ونفس نص الـMock (RULE-N167)
            if (receipt.Status == InvoiceStatus.Cancelled)
                return Result.Failure("السند ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — يُعكس بعكس العملية لأرشفة البيانات (RULE-N263)
            if (receipt.Status == InvoiceStatus.Posted)
                return Result.Failure("لا يمكن إلغاء سند قبض مُرحَّل — يجب عكسه بمستند عكس", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                receipt.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Customer receipt {Id} cancelled by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation cancelling customer receipt {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling customer receipt {Id}", id);
            return Result.Failure("حدث خطأ أثناء إلغاء سند القبض");
        }
    }

    public async Task<Result<CustomerReceiptDto>> AddApplicationAsync(int receiptId, AddReceiptApplicationRequest request, CancellationToken ct)
    {
        try
        {
            return await _uow.ExecuteTransactionAsync<Result<CustomerReceiptDto>>(async () =>
            {
                var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receiptId, ct, "Applications", "Applications.SalesInvoice");
                if (receipt == null)
                    return Result<CustomerReceiptDto>.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

                // R-5: التخصيص مسموح للسند في حالة المسودة فقط
                if (receipt.Status != InvoiceStatus.Draft)
                    return Result<CustomerReceiptDto>.Failure(
                        "لا يمكن إضافة تخصيصات لسند قبض مرحّل أو ملغي", ErrorCodes.InvalidOperation);

                // مجموع تخصيصات السند + المبلغ المطبق لا يتجاوز مبلغ السند · والمبلغ المطبق لا يتجاوز المتاح
                // على الفاتورة (المتبقي الفعّال ناقص تخصيصات المسودات الجارية) — البيت الواحد ValidateApplicationAsync
                var existingReceiptApplications = receipt.Applications?.Sum(a => a.AppliedAmount) ?? 0m;
                var validation = await ValidateApplicationAsync(
                    receipt, request.SalesInvoiceId, request.AppliedAmount, receipt.Amount,
                    existingReceiptApplications, Array.Empty<int>(), ct);
                if (validation.Error is not null)
                    return Result<CustomerReceiptDto>.Failure(validation.Error, validation.ErrorCode);

                var application = CustomerReceiptApplication.Create(
                    receiptId,
                    request.SalesInvoiceId,
                    request.AppliedAmount);

                receipt.AddApplication(application);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Application added to receipt {ReceiptId}: Invoice {InvoiceId}, Amount {AppliedAmount}",
                    receiptId, request.SalesInvoiceId, request.AppliedAmount);

                // Reload with full includes for the response
                var updatedReceipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receiptId, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
                return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(updatedReceipt!, null, ct));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation adding application to receipt {ReceiptId}: {Message}", receiptId, ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding application to customer receipt {ReceiptId}", receiptId);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء إضافة تخصيص السند");
        }
    }

    public async Task<Result<CustomerReceiptDto>> ReplaceApplicationAsync(
        int receiptId, int salesInvoiceId, decimal newAmount, int userId, CancellationToken ct)
    {
        try
        {
            if (newAmount < 0m)
                return Result<CustomerReceiptDto>.Failure(
                    "المبلغ المطبق يجب أن يكون أكبر من الصفر", ErrorCodes.ValidationError);

            return await _uow.ExecuteTransactionAsync<Result<CustomerReceiptDto>>(async () =>
            {
                var receipt = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receiptId, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");
                if (receipt == null)
                    return Result<CustomerReceiptDto>.Failure("سند القبض غير موجود", ErrorCodes.NotFound);

                // التعديل/الحذف مسموح للمسودة فقط (RULE-N263: المُرحَّل يُعكس لا يُعدَّل)
                if (receipt.Status != InvoiceStatus.Draft)
                    return Result<CustomerReceiptDto>.Failure(
                        "لا يمكن تعديل تخصيصات سند قبض مرحّل أو ملغي", ErrorCodes.InvalidOperation);

                var existingApplications = receipt.Applications
                    .Where(a => a.SalesInvoiceId == salesInvoiceId)
                    .ToList();
                if (existingApplications.Count == 0)
                    return Result<CustomerReceiptDto>.Failure(
                        "لا يوجد تخصيص قائم لهذه الفاتورة على سند القبض", ErrorCodes.NotFound);

                var existingIds = existingApplications.Select(a => a.Id).ToList();
                var oldAmount = FinancialRounding.Money(existingApplications.Sum(a => a.AppliedAmount));

                // مجموع تخصيصات السند بعد الاستبدال ≤ مبلغ السند · والمبلغ الجديد ≤ المتاح على الفاتورة
                // (التخصيص القائم المستبدَل يُستثنى من حجز المسودات — excluded: existingIds) — البيت الواحد ValidateApplicationAsync
                var otherAllocated = FinancialRounding.Money(
                    receipt.Applications.Where(a => a.SalesInvoiceId != salesInvoiceId).Sum(a => a.AppliedAmount));

                if (newAmount > 0m)
                {
                    var validation = await ValidateApplicationAsync(
                        receipt, salesInvoiceId, newAmount, receipt.Amount, otherAllocated, existingIds, ct);
                    if (validation.Error is not null)
                        return Result<CustomerReceiptDto>.Failure(validation.Error, validation.ErrorCode);
                }

                // الاستبدال: حذف التخصيص القائم ثم بديله بالمبلغ الجديد (newAmount == 0 ⇒ حذف بلا بديل)
                _uow.CustomerReceiptApplications.DeleteRange(existingApplications);
                if (newAmount > 0m)
                {
                    var replacement = CustomerReceiptApplication.Create(receiptId, salesInvoiceId, newAmount);
                    await _uow.CustomerReceiptApplications.AddAsync(replacement, ct);
                }

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Receipt {ReceiptId} application on invoice {InvoiceId} replaced: {OldAmount} -> {NewAmount} by User {UserId}",
                    receiptId, salesInvoiceId, oldAmount, newAmount, userId);

                var applications = await _uow.CustomerReceiptApplications.ToListAsync(
                    a => a.CustomerReceiptId == receiptId, null, ct, false, "SalesInvoice");
                return Result<CustomerReceiptDto>.Success(await BuildDtoAsync(receipt, applications, ct));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation replacing application on receipt {ReceiptId}: {Message}", receiptId, ex.Message);
            return Result<CustomerReceiptDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error replacing application on customer receipt {ReceiptId}", receiptId);
            return Result<CustomerReceiptDto>.Failure("حدث خطأ أثناء تعديل تخصيص السند");
        }
    }

    // ─── Private Helpers ─────────────────────────────────

    // ─── G8-F1a: بيت واحد لأسماء العميل/الصندوق (RULE-N172) ─────────────────────

    /// <summary>
    /// أسماء العملاء بمفاتيح المعرّفات عبر IgnoreQueryFilters — العميل المعطّل يبقى باسمه في
    /// المستندات التاريخية (لا Include مفلتر بـIsActive — RULE-N251).
    /// </summary>
    private async Task<Dictionary<int, string>> GetCustomerNamesAsync(IEnumerable<int> customerIds, CancellationToken ct)
    {
        var ids = customerIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<int, string>();

        return (await _uow.Customers.ToListAsync(
                c => ids.Contains(c.Id), null, ct, ignoreQueryFilters: true))
            .ToDictionary(c => c.Id, c => c.Name);
    }

    /// <summary>أسماء الصناديق بمفاتيح المعرّفات عبر IgnoreQueryFilters (الصندوق المعطّل يبقى باسمه).</summary>
    private async Task<Dictionary<int, string>> GetCashBoxNamesAsync(IEnumerable<int> cashBoxIds, CancellationToken ct)
    {
        var ids = cashBoxIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<int, string>();

        return (await _uow.CashBoxes.ToListAsync(
                b => ids.Contains(b.Id), null, ct, ignoreQueryFilters: true))
            .ToDictionary(b => b.Id, b => b.Name);
    }

    private static string? ResolveName(Dictionary<int, string> names, int id, string? fallback)
        => names.TryGetValue(id, out var name) ? name : fallback;

    private async Task<CustomerReceiptDto> BuildDtoAsync(
        CustomerReceipt receipt,
        IReadOnlyCollection<CustomerReceiptApplication>? applications,
        CancellationToken ct)
    {
        var customerNames = await GetCustomerNamesAsync(new[] { receipt.CustomerId }, ct);
        var cashBoxNames = await GetCashBoxNamesAsync(new[] { receipt.CashBoxId }, ct);
        return MapToDto(
            receipt,
            ResolveName(customerNames, receipt.CustomerId, receipt.Customer?.Name),
            ResolveName(cashBoxNames, receipt.CashBoxId, receipt.CashBox?.Name),
            applications);
    }

    // نوع الطرف الثالث (R-12): 1 عميل · 2 مورد — نفس اصطلاح CashReversalService/Direct/Mock (RULE-N167).
    private const byte ThirdPartyKindCustomer = 1;
    private const byte ThirdPartyKindSupplier = 2;

    /// <summary>
    /// تحقق نوع الطرف الثالث الاختياري — نفس نص CashReversalService/Direct/Mock حرفياً (RULE-N167):
    /// النوع (إن أُرسل) يجب أن يكون ∈ {1 عميل · 2 مورد}.
    /// </summary>
    private static (string? Error, string? ErrorCode) ValidateThirdPartyRequest(byte? thirdPartyKind)
    {
        if (thirdPartyKind.HasValue &&
            thirdPartyKind.Value != ThirdPartyKindCustomer &&
            thirdPartyKind.Value != ThirdPartyKindSupplier)
            return ("الطرف الثالث غير موجود.", ErrorCodes.NotFound);

        return (null, null);
    }

    /// <summary>
    /// البيت الواحد لتحقق التخصيص على فاتورة مبيعات (RULE-N172): المبلغ &gt; 0 · الفاتورة موجودة ومُرحَّلة
    /// ولعميل السند · مجموع التخصيصات الباقية + المبلغ ≤ مبلغ السند · المبلغ ≤ المتاح الفعّال للفاتورة.
    /// <paramref name="otherAllocatedTotal"/> مجموع التخصيصات الباقية على السند بعد الاستبدال،
    /// و<paramref name="excludedApplicationIds"/> تخصيصات قائمة تُستثنى من حجز المسودات (تُستبدَل).
    /// </summary>
    private async Task<(string? Error, string? ErrorCode)> ValidateApplicationAsync(
        CustomerReceipt receipt,
        int salesInvoiceId,
        decimal amount,
        decimal receiptAmount,
        decimal otherAllocatedTotal,
        IReadOnlyCollection<int> excludedApplicationIds,
        CancellationToken ct)
    {
        if (amount <= 0m)
            return ("المبلغ المطبق يجب أن يكون أكبر من الصفر", ErrorCodes.ValidationError);

        var invoice = await _uow.SalesInvoices.FirstOrDefaultAsync(si => si.Id == salesInvoiceId, ct);
        if (invoice == null)
            return ("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status != InvoiceStatus.Posted)
            return ("لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة", ErrorCodes.InvalidOperation);

        if (invoice.CustomerId != receipt.CustomerId)
            return ("فاتورة المبيعات لا تنتمي إلى عميل سند القبض", ErrorCodes.ValidationError);

        if (otherAllocatedTotal + amount > receiptAmount)
            return ("مجموع تخصيصات السند أكبر من مبلغ السند", ErrorCodes.ValidationError);

        // المتاح على الفاتورة = المتبقي الفعّال (البيت الواحد CustomerReceiptApplicationCalculator —
        // صافي تخصيصات المُرحَّلة بعد العكس المُرحَّل) ناقص تخصيصات المسودات الجارية (غير المُرحَّلة)
        var availableRemaining = await GetAvailableForApplicationAsync(invoice, excludedApplicationIds, ct);
        if (amount > availableRemaining)
            return ("المبلغ المطبق أكبر من متبقي الفاتورة", ErrorCodes.ValidationError);

        return (null, null);
    }

    /// <summary>
    /// المتاح للتخصيص على فاتورة مبيعات = المتبقي الفعّال (من البيت الواحد
    /// <see cref="CustomerReceiptApplicationCalculator"/> — المدفوع المخزَّن + صافي تخصيصات السندات المُرحَّلة
    /// بعد خصم العكس المُرحَّل) ناقص تخصيصات المسودات الجارية (غير المُرحَّلة) على الفاتورة.
    /// <paramref name="excludedApplicationIds"/> يستثني تخصيصاً قائماً يُستبدل (<see cref="ReplaceApplicationAsync"/>).
    /// </summary>
    private async Task<decimal> GetAvailableForApplicationAsync(
        SalesInvoice invoice, IReadOnlyCollection<int> excludedApplicationIds, CancellationToken ct)
    {
        var postedApplied = await CustomerReceiptApplicationCalculator.GetPostedAppliedAsync(_uow, invoice.Id, ct);
        var effectiveRemaining = CustomerReceiptApplicationCalculator.EffectiveRemaining(
            invoice.NetTotal, invoice.PaidAmount, postedApplied);

        var draftApplications = await _uow.CustomerReceiptApplications.ToListAsync(
            a => a.SalesInvoiceId == invoice.Id
                 && a.CustomerReceipt != null
                 && a.CustomerReceipt.Status == InvoiceStatus.Draft,
            null, ct);

        var reservedByDrafts = FinancialRounding.Money(draftApplications
            .Where(a => !excludedApplicationIds.Contains(a.Id))
            .Sum(a => a.AppliedAmount));

        return Math.Max(0m, FinancialRounding.Money(effectiveRemaining - reservedByDrafts));
    }

    private static CustomerReceiptDto MapToDto(
        CustomerReceipt receipt,
        string? customerName,
        string? cashBoxName,
        IReadOnlyCollection<CustomerReceiptApplication>? applications = null)
    {
        var applicationRows = applications ?? receipt.Applications;
        return new CustomerReceiptDto(
            receipt.Id,
            receipt.ReceiptNo,
            receipt.ReceiptDate,
            receipt.CustomerId,
            customerName ?? receipt.Customer?.Name,
            receipt.CashBoxId,
            cashBoxName ?? receipt.CashBox?.Name,
            receipt.Amount,
            (byte)receipt.PaymentMethod,
            GetPaymentMethodName(receipt.PaymentMethod),
            receipt.Notes,
            (byte)receipt.Status,
            GetStatusName(receipt.Status),
            receipt.PostedAt,
            applicationRows?.Select(a => new CustomerReceiptApplicationDto(
                a.Id,
                a.CustomerReceiptId,
                a.SalesInvoiceId,
                a.SalesInvoice?.InvoiceNo,
                a.AppliedAmount,
                true // IsActive
            )).ToList(),
            true, // IsActive
            receipt.CreatedByUserName,
            receipt.UpdatedByUserName,
            receipt.ThirdPartyId,
            receipt.ThirdPartyKind
        );
    }

    private static string? GetPaymentMethodName(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "نقدي",
        PaymentMethod.Cheque => "شيك",
        PaymentMethod.BankTransfer => "تحويل بنكي",
        PaymentMethod.CreditCard => "بطاقة ائتمان",
        _ => null
    };

    private static string? GetStatusName(InvoiceStatus status) => status switch
    {
        InvoiceStatus.Draft => "مسودة",
        InvoiceStatus.Posted => "مرحّل",
        InvoiceStatus.Cancelled => "ملغي",
        _ => null
    };
}
