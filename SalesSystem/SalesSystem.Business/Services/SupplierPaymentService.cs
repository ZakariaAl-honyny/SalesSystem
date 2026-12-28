using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Business.Services;

public class SupplierPaymentService : ISupplierPaymentService
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ILogger<SupplierPaymentService> _logger;

    public SupplierPaymentService(
        IUnitOfWork uow,
        IDocumentSequenceService sequenceService,
        ILogger<SupplierPaymentService> logger)
    {
        _uow = uow;
        _sequenceService = sequenceService;
        _logger = logger;
    }

    public async Task<Result<SupplierPaymentDto>> CreateAsync(CreateSupplierPaymentRequest request, int userId, CancellationToken ct)
    {
        try
        {
            return await _uow.ExecuteTransactionAsync<Result<SupplierPaymentDto>>(async () =>
            {
                // G8-F1a: حرّاس الصندوق/طريقة الدفع قبل أي كتابة — نفس نص CustomerReceiptService (RULE-N167)
                if (request.CashBoxId is not int cashBoxId || cashBoxId <= 0)
                    return Result<SupplierPaymentDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);
                var cashBoxExists = await _uow.CashBoxes.AnyAsync(b => b.Id == cashBoxId, ct);
                if (!cashBoxExists)
                    return Result<SupplierPaymentDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
                if ((int)request.PaymentMethod < 1 || (int)request.PaymentMethod > 4)
                    return Result<SupplierPaymentDto>.Failure("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);

                // D-08: reserve the document number inside the save transaction
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.SupplierPayment, request.PaymentNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<SupplierPaymentDto>.Failure(seqResult.Error ?? "فشل في توليد رقم السداد");

                var paymentNo = seqResult.Value;

                // M1: يشمل السند الملغى أيضاً (الفهرس الفريد على الرقم يغطيه) فلا يُعاد استخدام الرقم
                var duplicateNo = await _uow.SupplierPayments.AnyIgnoreFiltersAsync(p => p.PaymentNo == paymentNo, ct);
                if (duplicateNo)
                    return Result<SupplierPaymentDto>.Failure("رقم سند الصرف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Validate supplier exists
                var supplier = await _uow.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId, ct);
                if (supplier == null)
                    return Result<SupplierPaymentDto>.Failure("المورد غير موجود", ErrorCodes.NotFound);

                // Validate linked purchase invoice (when provided) BEFORE saving the payment
                PurchaseInvoice? invoice = null;
                if (request.PurchaseInvoiceId is int invoiceId)
                {
                    // Nit #9: لا حاجة لتحميل "Items" هنا — الفاتورة تُستخدم للتحقق من المتبقي فقط
                    invoice = await _uow.PurchaseInvoices.FirstOrDefaultAsync(i => i.Id == invoiceId, ct);
                    if (invoice == null)
                        return Result<SupplierPaymentDto>.Failure("فاتورة الشراء غير موجودة", ErrorCodes.NotFound);

                    if (invoice.SupplierId != request.SupplierId)
                        return Result<SupplierPaymentDto>.Failure("فاتورة الشراء لا تتبع المورد المحدد", ErrorCodes.ValidationError);

                    if (invoice.Status != InvoiceStatus.Posted)
                        return Result<SupplierPaymentDto>.Failure("لا يمكن سداد إلا فاتورة شراء مُرحّلة", ErrorCodes.InvalidOperation);

                    // B1/B2: المتبقي الفعلي = NetTotal − (PaidAmount المخزَّن + تخصيصات السندات المرحّلة)
                    var postedApplied = await SupplierPaymentApplicationCalculator
                        .GetPostedAppliedAsync(_uow, invoice.Id, ct);
                    var effectiveRemaining = SupplierPaymentApplicationCalculator
                        .EffectiveRemaining(invoice.NetTotal, invoice.PaidAmount, postedApplied);
                    if (request.Amount > effectiveRemaining)
                        return Result<SupplierPaymentDto>.Failure("المبلغ أكبر من المتبقي في الفاتورة", ErrorCodes.ValidationError);
                }

                var payment = SupplierPayment.Create(
                    paymentNo: paymentNo,
                    supplierId: request.SupplierId,
                    amount: request.Amount,
                    paymentMethod: (PaymentMethod)request.PaymentMethod,
                    referenceNo: null,
                    notes: request.Notes,
                    cashBoxId: request.CashBoxId,
                    paymentDate: request.PaymentDate.HasValue
                        ? DateOnly.FromDateTime(request.PaymentDate.Value)
                        : DateOnly.FromDateTime(DateTime.Today),
                    thirdPartyId: request.ThirdPartyId,
                    thirdPartyKind: request.ThirdPartyKind);

                // R-1: سند صرف المورد يُرحَّل فور الإنشاء ليؤثر في الصندوق/رصيد المورد (الواجهة لا تعرض زر ترحيل)
                payment.Post();

                await _uow.SupplierPayments.AddAsync(payment, ct);
                await _uow.SaveChangesAsync(ct);

                if (invoice != null)
                {
                    var application = SupplierPaymentApplication.Create(payment.Id, invoice.Id, request.Amount);
                    await _uow.SupplierPaymentApplications.AddAsync(application, ct);
                    await _uow.SaveChangesAsync(ct);

                    _logger.LogInformation(
                        "Supplier payment {PaymentId} applied to purchase invoice {InvoiceId} — Amount: {Amount}",
                        payment.Id, invoice.Id, request.Amount);
                }

                _logger.LogInformation(
                    "Supplier payment created (No: {PaymentNo}, ID: {Id}) by User {UserId}",
                    payment.PaymentNo, payment.Id, userId);

                return Result<SupplierPaymentDto>.Success(MapToDto(payment, supplier, invoice?.Id));
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating supplier payment: {Message}", ex.Message);
            return Result<SupplierPaymentDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating supplier payment");
            return Result<SupplierPaymentDto>.Failure("حدث خطأ أثناء إنشاء سند الصرف");
        }
    }

    public async Task<Result<PagedResult<SupplierPaymentDto>>> GetAllAsync(
        string? search, DateTime? from, DateTime? to, int page, int pageSize, CancellationToken ct)
    {
        try
        {
            // Pre-parse search for numeric matching (expression trees can't contain out vars)
            int? searchPaymentNo = null;
            if (!string.IsNullOrEmpty(search) && int.TryParse(search, out var parsedNo))
                searchPaymentNo = parsedNo;

            var fromDate = from.ToDateOnlyOrNull();
            var toDate = to.ToDateOnlyOrNull();
            var (items, totalCount) = await _uow.SupplierPayments.GetPagedAsync(
                predicate: p =>
                    (string.IsNullOrEmpty(search) ||
                     (searchPaymentNo.HasValue && p.PaymentNo == searchPaymentNo.Value) ||
                     (p.Supplier != null && p.Supplier.Name.Contains(search))) &&
                    (!fromDate.HasValue || p.PaymentDate >= fromDate.Value) &&
                    (!toDate.HasValue || p.PaymentDate <= toDate.Value),
                orderConfig: q => q.OrderByDescending(p => p.PaymentDate),
                page,
                pageSize,
                ct,
                ignoreQueryFilters: true,
                includePaths: new[] { "Supplier", "Applications" });

            var dtos = items.Select(p => MapToDto(p, p.Supplier, FirstPurchaseInvoiceId(p))).ToList();

            var result = PagedResult<SupplierPaymentDto>.Create(dtos, totalCount, page, pageSize);
            return Result<PagedResult<SupplierPaymentDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier payments");
            return Result<PagedResult<SupplierPaymentDto>>.Failure("حدث خطأ أثناء استرجاع سندات الصرف");
        }
    }

    public async Task<Result<SupplierPaymentDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        try
        {
            // Minor #6: توحيد السياسة مع GetAllAsync/CancelAsync — يشمل السند الملغي
            var payment = await _uow.SupplierPayments.FirstOrDefaultIgnoreFiltersAsync(
                p => p.Id == id, ct, "Supplier", "Applications");
            if (payment == null)
                return Result<SupplierPaymentDto>.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            return Result<SupplierPaymentDto>.Success(MapToDto(payment, payment.Supplier, FirstPurchaseInvoiceId(payment)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier payment {Id}", id);
            return Result<SupplierPaymentDto>.Failure("حدث خطأ أثناء استرجاع بيانات سند الصرف");
        }
    }

    public async Task<Result<SupplierPaymentDto>> UpdateAsync(int id, UpdateSupplierPaymentRequest request, int userId, CancellationToken ct)
    {
        try
        {
            // G8-F1a: الإلغاء مُفلتر من الاستعلام العام — يُقرأ بـIgnoreQueryFilters ليُرفض بالحالة لا «غير موجود»
            var payment = await _uow.SupplierPayments.FirstOrDefaultIgnoreFiltersAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result<SupplierPaymentDto>.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            // R-10: لا يُعدَّل سند صرف مرحّل أو ملغي (الإنشاء يخرج مرحّلاً — R-1)
            if (payment.Status != InvoiceStatus.Draft)
                return Result<SupplierPaymentDto>.Failure(
                    "لا يمكن تعديل سند صرف مرحل أو ملغي", ErrorCodes.InvalidOperation);

            payment.Update(
                amount: request.Amount,
                paymentMethod: (PaymentMethod)request.PaymentMethod,
                paymentDate: request.PaymentDate.ToDateOnlyOrNull(),
                notes: request.Notes,
                thirdPartyId: request.ThirdPartyId,
                thirdPartyKind: request.ThirdPartyKind);

            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Supplier payment {Id} updated by User {UserId}", id, userId);
            return Result<SupplierPaymentDto>.Success(MapToDto(payment, payment.Supplier));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating supplier payment {Id}: {Message}", id, ex.Message);
            return Result<SupplierPaymentDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating supplier payment {Id}", id);
            return Result<SupplierPaymentDto>.Failure("حدث خطأ أثناء تحديث سند الصرف");
        }
    }

    public async Task<Result> PostAsync(int id, int userId, CancellationToken ct)
    {
        try
        {
            // G8-F1a: الإلغاء مُفلتر من الاستعلام العام — يُقرأ بـIgnoreQueryFilters ليُرفض بالحالة لا «غير موجود»
            var payment = await _uow.SupplierPayments.FirstOrDefaultIgnoreFiltersAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            // G8-F1a: حارس الحالة — الملغى يُرفض بالنص الموحّد قبل أي كتابة (RULE-N167)
            if (payment.Status == InvoiceStatus.Cancelled)
                return Result.Failure("سند الصرف ملغي بالفعل.", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                payment.Post();

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Supplier payment {Id} posted by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation posting supplier payment {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error posting supplier payment {Id}", id);
            return Result.Failure("حدث خطأ أثناء ترحيل سند الصرف");
        }
    }

    public async Task<Result> CancelAsync(int id, int userId, CancellationToken ct)
    {
        try
        {
            // m1: شمل السند الملغى (الفهرس الفريد على الرقم يغطيه) حتى تُرفض إعادة الإلغاء بوضوح
            var payment = await _uow.SupplierPayments.FirstOrDefaultIgnoreFiltersAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            if (payment.Status == InvoiceStatus.Cancelled)
                return Result.Failure("سند الصرف ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — يُعكس بعكس العملية لأرشفة البيانات (RULE-N263)
            if (payment.Status == InvoiceStatus.Posted)
                return Result.Failure("لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                // M2: لا تُحذف التخصيصات ولا تُمسّ الفواتير — تبقى التخصيصات للسجل التاريخي،
                // والحسابات تستثنيها تلقائياً لأن الحاسبة تشترط Status == Posted.
                payment.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Supplier payment {Id} cancelled by User {UserId} (applications retained for history)",
                    id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation cancelling supplier payment {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling supplier payment {Id}", id);
            return Result.Failure("حدث خطأ أثناء إلغاء سند الصرف");
        }
    }

    // m2 (قرار المالك): لا حذف فعلي لسندات الصرف — التفويض الكامل إلى الإلغاء (الذي يستبقي التخصيصات)
    public Task<Result> DeleteAsync(int id, int userId, CancellationToken ct) => CancelAsync(id, userId, ct);

    // ─── Private Helpers ─────────────────────────────────

    private static int? FirstPurchaseInvoiceId(SupplierPayment payment)
        => payment.Applications
            .OrderBy(a => a.Id)
            .Select(a => (int?)a.PurchaseInvoiceId)
            .FirstOrDefault();

    private static SupplierPaymentDto MapToDto(
        SupplierPayment payment, Supplier? supplier, int? purchaseInvoiceId = null)
    {
        return new SupplierPaymentDto(
            payment.Id,
            payment.PaymentNo.ToString(),
            payment.SupplierId,
            supplier?.Name ?? string.Empty,
            payment.Amount,
            (byte)payment.PaymentMethod,
            payment.PaymentDate,
            purchaseInvoiceId,
            payment.Notes,
            CashBoxId: payment.CashBoxId,
            Status: (byte)payment.Status,
            StatusName: GetStatusName(payment.Status),
            ThirdPartyId: payment.ThirdPartyId,
            ThirdPartyKind: payment.ThirdPartyKind);
    }

    private static string? GetStatusName(InvoiceStatus status) => status switch
    {
        InvoiceStatus.Draft => "مسودة",
        InvoiceStatus.Posted => "مرحّل",
        InvoiceStatus.Cancelled => "ملغي",
        _ => null
    };
}
