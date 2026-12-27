using Microsoft.Extensions.Logging;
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
            var dtos = receipts.Select(MapToDto).ToList();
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

            return Result<CustomerReceiptDto>.Success(MapToDto(receipt));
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
                    notes: request.Notes);

                await _uow.CustomerReceipts.AddAsync(receipt, ct);
                await _uow.SaveChangesAsync(ct);

                var loaded = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                    r => r.Id == receipt.Id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");

                _logger.LogInformation("Customer receipt created (No: {ReceiptNo}, ID: {Id}) by User {UserId}",
                    receipt.ReceiptNo, receipt.Id, userId);
                return Result<CustomerReceiptDto>.Success(MapToDto(loaded ?? receipt));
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

            receipt.Update(
                request.CashBoxId,
                request.Amount,
                request.Notes,
                (PaymentMethod)request.PaymentMethod);

            await _uow.SaveChangesAsync(ct);

            var updated = await _uow.CustomerReceipts.FirstOrDefaultAsync(
                r => r.Id == id, ct, "Customer", "CashBox", "Applications", "Applications.SalesInvoice");

            _logger.LogInformation("Customer receipt {Id} updated by User {UserId}", id, userId);
            return Result<CustomerReceiptDto>.Success(MapToDto(updated ?? receipt));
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

                if (request.AppliedAmount <= 0)
                    return Result<CustomerReceiptDto>.Failure(
                        "المبلغ المطبق يجب أن يكون أكبر من الصفر", ErrorCodes.ValidationError);

                var invoice = await _uow.SalesInvoices.FirstOrDefaultAsync(
                    si => si.Id == request.SalesInvoiceId, ct);
                if (invoice == null)
                    return Result<CustomerReceiptDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

                if (invoice.Status != InvoiceStatus.Posted)
                    return Result<CustomerReceiptDto>.Failure(
                        "لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة", ErrorCodes.InvalidOperation);

                if (invoice.CustomerId != receipt.CustomerId)
                    return Result<CustomerReceiptDto>.Failure(
                        "فاتورة المبيعات لا تنتمي إلى عميل سند القبض", ErrorCodes.ValidationError);

                // مجموع تخصيصات السند + المبلغ المطبق لا يتجاوز مبلغ السند
                var existingReceiptApplications = receipt.Applications?.Sum(a => a.AppliedAmount) ?? 0m;
                if (existingReceiptApplications + request.AppliedAmount > receipt.Amount)
                    return Result<CustomerReceiptDto>.Failure(
                        "مجموع تخصيصات السند أكبر من مبلغ السند", ErrorCodes.ValidationError);

                // المبلغ المطبق لا يتجاوز المتبقي غير المخصص من الفاتورة
                // (تُستبعد تخصيصات سندات القبض الملغاة — لا تحجز من متبقي الفاتورة)
                var existingInvoiceApplications = await _uow.CustomerReceiptApplications.ToListAsync(
                    a => a.SalesInvoiceId == invoice.Id, null, ct, false, "CustomerReceipt");
                var alreadyAppliedToInvoice = existingInvoiceApplications
                    .Where(a => a.CustomerReceipt != null && a.CustomerReceipt.Status != InvoiceStatus.Cancelled)
                    .Sum(a => a.AppliedAmount);
                var availableRemaining = invoice.RemainingAmount - alreadyAppliedToInvoice;
                if (request.AppliedAmount > availableRemaining)
                    return Result<CustomerReceiptDto>.Failure(
                        "المبلغ المطبق أكبر من متبقي الفاتورة", ErrorCodes.ValidationError);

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
                return Result<CustomerReceiptDto>.Success(MapToDto(updatedReceipt!));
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

    // ─── Private Helpers ─────────────────────────────────

    private static CustomerReceiptDto MapToDto(CustomerReceipt receipt)
    {
        return new CustomerReceiptDto(
            receipt.Id,
            receipt.ReceiptNo,
            receipt.ReceiptDate,
            receipt.CustomerId,
            receipt.Customer?.Name,
            receipt.CashBoxId,
            receipt.CashBox?.Name,
            receipt.Amount,
            (byte)receipt.PaymentMethod,
            GetPaymentMethodName(receipt.PaymentMethod),
            receipt.Notes,
            (byte)receipt.Status,
            GetStatusName(receipt.Status),
            receipt.PostedAt,
            receipt.Applications?.Select(a => new CustomerReceiptApplicationDto(
                a.Id,
                a.CustomerReceiptId,
                a.SalesInvoiceId,
                a.SalesInvoice?.InvoiceNo,
                a.AppliedAmount,
                true // IsActive
            )).ToList(),
            true, // IsActive
            receipt.CreatedByUserName,
            receipt.UpdatedByUserName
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
