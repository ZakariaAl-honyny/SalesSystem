using Microsoft.Extensions.Logging;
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
                // D-08: reserve the document number inside the save transaction
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.SupplierPayment, request.PaymentNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<SupplierPaymentDto>.Failure(seqResult.Error ?? "فشل في توليد رقم السداد");

                var paymentNo = seqResult.Value;

                var duplicateNo = await _uow.SupplierPayments.AnyAsync(p => p.PaymentNo == paymentNo, ct);
                if (duplicateNo)
                    return Result<SupplierPaymentDto>.Failure("رقم سند الصرف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Validate supplier exists
                var supplier = await _uow.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId, ct);
                if (supplier == null)
                    return Result<SupplierPaymentDto>.Failure("المورد غير موجود", ErrorCodes.NotFound);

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
                        : DateOnly.FromDateTime(DateTime.UtcNow));

                // R-1: سند صرف المورد يُرحَّل فور الإنشاء ليؤثر في الصندوق/رصيد المورد (الواجهة لا تعرض زر ترحيل)
                payment.Post();

                await _uow.SupplierPayments.AddAsync(payment, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Supplier payment created (No: {PaymentNo}, ID: {Id}) by User {UserId}",
                    payment.PaymentNo, payment.Id, userId);

                return Result<SupplierPaymentDto>.Success(MapToDto(payment, supplier));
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
                ignoreQueryFilters: false,
                includePaths: new[] { "Supplier" });

            var dtos = items.Select(p => MapToDto(p, p.Supplier)).ToList();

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
            var payment = await _uow.SupplierPayments.FirstOrDefaultAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result<SupplierPaymentDto>.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            return Result<SupplierPaymentDto>.Success(MapToDto(payment, payment.Supplier));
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
            var payment = await _uow.SupplierPayments.FirstOrDefaultAsync(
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
                notes: request.Notes);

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
            var payment = await _uow.SupplierPayments.FirstOrDefaultAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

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
            var payment = await _uow.SupplierPayments.FirstOrDefaultAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                payment.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Supplier payment {Id} cancelled by User {UserId}", id, userId);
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

    public async Task<Result> DeleteAsync(int id, int userId, CancellationToken ct)
    {
        try
        {
            var payment = await _uow.SupplierPayments.FirstOrDefaultAsync(
                p => p.Id == id, ct, "Supplier");
            if (payment == null)
                return Result.Failure("سند الصرف غير موجود", ErrorCodes.NotFound);

            if (payment.Status == InvoiceStatus.Cancelled)
                return Result.Failure("سند الصرف ملغي بالفعل", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                payment.UpdateTimestamp();
                _uow.SupplierPayments.DeleteRange(new[] { payment });
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Supplier payment {Id} deleted (cancelled) by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting supplier payment {Id}", id);
            return Result.Failure("حدث خطأ أثناء حذف سند الصرف");
        }
    }

    // ─── Private Helpers ─────────────────────────────────

    private static SupplierPaymentDto MapToDto(SupplierPayment payment, Supplier? supplier)
    {
        return new SupplierPaymentDto(
            payment.Id,
            payment.PaymentNo.ToString(),
            payment.SupplierId,
            supplier?.Name ?? string.Empty,
            payment.Amount,
            (byte)payment.PaymentMethod,
            payment.PaymentDate,
            null,  // PurchaseInvoiceId not on SupplierPayment entity
            payment.Notes,
            CashBoxId: payment.CashBoxId,
            Status: (byte)payment.Status,
            StatusName: GetStatusName(payment.Status));
    }

    private static string? GetStatusName(InvoiceStatus status) => status switch
    {
        InvoiceStatus.Draft => "مسودة",
        InvoiceStatus.Posted => "مرحّل",
        InvoiceStatus.Cancelled => "ملغي",
        _ => null
    };
}
