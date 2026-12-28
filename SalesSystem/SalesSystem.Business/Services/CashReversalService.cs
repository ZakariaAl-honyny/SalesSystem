using System.Globalization;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Common.Helpers;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;

namespace SalesSystem.Business.Services;

/// <summary>
/// خدمة سند العكس النقدي باتجاهين (TASK-084 — قرار المالك 2026-12-28 · Stage B):
/// <list type="bullet">
/// <item>T3 <see cref="CashReversalDirection.CustomerReceiptReversal"/>: عكس سند قبض عميل = صرف للعميل.</item>
/// <item>T4 <see cref="CashReversalDirection.SupplierPaymentReversal"/>: عكس سند صرف مورد = قبض من المورد.</item>
/// </list>
/// القواعد المنفَّذة (R-04 · R-20): الأصل موجود ومُرحَّل (لا مسودة/ملغي/عاكس) · الطرف مطابق ·
/// Σ العكوس غير الملغاة + المبلغ ≤ مبلغ الأصل · إن كان للأصل تخصيص قابل للعكس على فاتورة ⇒
/// اختيار الفاتورة إلزامي والسقف = المخصّص − العكوس المرتبطة بها · العاكس يُحفظ مسودة ثم يُرحَّل ·
/// المسودة فقط تُعدَّل وتُلغى (RULE-N263: المُرحَّل يُعكس لا يُلغى).
/// </summary>
public class CashReversalService : ICashReversalService
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ILogger<CashReversalService> _logger;

    public CashReversalService(
        IUnitOfWork uow,
        IDocumentSequenceService sequenceService,
        ILogger<CashReversalService> logger)
    {
        _uow = uow;
        _sequenceService = sequenceService;
        _logger = logger;
    }

    // ═══════════════════════════════════════════════
    // Queries
    // ═══════════════════════════════════════════════

    public async Task<Result<List<CashReversalDto>>> GetAllAsync(
        byte? direction = null,
        byte? status = null,
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        CancellationToken ct = default)
    {
        try
        {
            var fromDate = from.ToDateOnlyOrNull();
            var toDate = to.ToDateOnlyOrNull();
            CashReversalDirection? directionFilter = direction.HasValue ? (CashReversalDirection)direction.Value : null;
            InvoiceStatus? statusFilter = status.HasValue ? (InvoiceStatus)status.Value : null;

            var reversals = await _uow.CashReversals.ToListAsync(
                r => (!directionFilter.HasValue || r.Direction == directionFilter.Value)
                  && (!statusFilter.HasValue || r.Status == statusFilter.Value)
                  && (!fromDate.HasValue || r.ReversalDate >= fromDate.Value)
                  && (!toDate.HasValue || r.ReversalDate <= toDate.Value),
                q => q.OrderByDescending(r => r.ReversalDate).ThenByDescending(r => r.Id),
                ct,
                ignoreQueryFilters: true);

            var dtos = await BuildDtosAsync(reversals, ct);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                dtos = dtos.Where(d =>
                    d.DocumentNo.ToString(CultureInfo.InvariantCulture).Contains(term, StringComparison.OrdinalIgnoreCase)
                    || (d.Notes != null && d.Notes.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || (d.PartyName != null && d.PartyName.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || (d.OriginalDocumentNo != null && d.OriginalDocumentNo.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || (d.InvoiceNo != null && d.InvoiceNo.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || (d.ThirdPartyDisplay != null && d.ThirdPartyDisplay.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            return Result<List<CashReversalDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cash reversals");
            return Result<List<CashReversalDto>>.Failure("حدث خطأ أثناء استرجاع سندات العكس");
        }
    }

    public async Task<Result<CashReversalDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var reversal = await _uow.CashReversals.FirstOrDefaultIgnoreFiltersAsync(r => r.Id == id, ct);
            if (reversal == null)
                return Result<CashReversalDto>.Failure("سند العكس غير موجود", ErrorCodes.NotFound);

            var dto = (await BuildDtosAsync(new[] { reversal }, ct))[0];
            return Result<CashReversalDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cash reversal {Id}", id);
            return Result<CashReversalDto>.Failure("حدث خطأ أثناء استرجاع بيانات سند العكس");
        }
    }

    public async Task<Result<int>> GetNextNumberAsync(CancellationToken ct = default)
    {
        try
        {
            var result = await _sequenceService.PeekNextAsync(DocumentSequenceKeys.CashReversal, ct);
            return result.IsSuccess
                ? Result<int>.Success(result.Value)
                : Result<int>.Failure(result.Error ?? "حدث خطأ أثناء قراءة الرقم المتسلسل");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error peeking next cash reversal number");
            return Result<int>.Failure("حدث خطأ أثناء قراءة الرقم المتسلسل");
        }
    }

    // ═══════════════════════════════════════════════
    // Commands
    // ═══════════════════════════════════════════════

    public async Task<Result<CashReversalDto>> CreateAsync(
        CreateCashReversalRequest request, int userId, CancellationToken ct = default)
    {
        try
        {
            var direction = (CashReversalDirection)request.Direction;

            return await _uow.ExecuteTransactionAsync<Result<CashReversalDto>>(async () =>
            {
                // S-? (Major #5 · Minor #14-a): التحقق كاملاً داخل المعاملة — لا نافذة سباق بين التحقق والحفظ
                // (ولا كتابة عند أي رفض — RULE-N213 يتراجع عند Failure)
                var validation = await ValidateAsync(
                    direction, request.OriginalDocumentId, request.PartyId, request.Amount,
                    request.CashBoxId, request.PaymentMethod, request.OriginalInvoiceId,
                    request.ThirdPartyId, request.ThirdPartyKind,
                    existingThirdPartyId: null, existingThirdPartyKind: null,
                    excludeReversalId: null, ct);
                if (validation.Error != null)
                    return Result<CashReversalDto>.Failure(validation.Error, validation.ErrorCode);

                var input = validation.Input!;

                // D-08: رقم سند العكس — المُدخل من الشاشة إن أُرسل (ReserveAsync يرفض ≤ 0 ويرفع التسلسل)، وإلا من التسلسل
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.CashReversal, request.DocumentNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<CashReversalDto>.Failure(seqResult.Error ?? "فشل في توليد رقم سند العكس");

                var documentNo = seqResult.Value;

                var duplicateNo = await _uow.CashReversals.AnyIgnoreFiltersAsync(r => r.DocumentNo == documentNo, ct);
                if (duplicateNo)
                    return Result<CashReversalDto>.Failure("رقم سند العكس مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                var reversal = CashReversal.Create(
                    documentNo: documentNo,
                    direction: direction,
                    originalDocumentId: request.OriginalDocumentId,
                    partyId: request.PartyId,
                    amount: request.Amount,
                    cashBoxId: request.CashBoxId,
                    paymentMethod: (PaymentMethod)request.PaymentMethod,
                    reversalDate: request.ReversalDate,
                    originalInvoiceId: input.InvoiceId,
                    notes: request.Notes,
                    thirdPartyId: input.ThirdPartyId,
                    thirdPartyKind: input.ThirdPartyKind);

                await _uow.CashReversals.AddAsync(reversal, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Cash reversal created (No: {DocumentNo}, ID: {Id}, Direction: {Direction}, Original: {OriginalId}, Amount: {Amount}) by User {UserId}",
                    reversal.DocumentNo, reversal.Id, reversal.Direction, reversal.OriginalDocumentId, reversal.Amount, userId);

                var dto = (await BuildDtosAsync(new[] { reversal }, ct))[0];
                return Result<CashReversalDto>.Success(dto);
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation creating cash reversal: {Message}", ex.Message);
            return Result<CashReversalDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating cash reversal");
            return Result<CashReversalDto>.Failure("حدث خطأ أثناء إنشاء سند العكس");
        }
    }

    public async Task<Result<CashReversalDto>> UpdateAsync(
        int id, UpdateCashReversalRequest request, int userId, CancellationToken ct = default)
    {
        try
        {
            // S-? (Minor #14-a): التحقق + التحديث داخل معاملة واحدة (لا نافذة سباق بين التحقق والحفظ)
            return await _uow.ExecuteTransactionAsync<Result<CashReversalDto>>(async () =>
            {
                var reversal = await _uow.CashReversals.FirstOrDefaultIgnoreFiltersAsync(r => r.Id == id, ct);
                if (reversal == null)
                    return Result<CashReversalDto>.Failure("سند العكس غير موجود", ErrorCodes.NotFound);

                if (reversal.Status != InvoiceStatus.Draft)
                    return Result<CashReversalDto>.Failure(
                        "لا يمكن تعديل مستند عاكس مرحّل أو ملغى.", ErrorCodes.InvalidOperation);

                var direction = (CashReversalDirection)request.Direction;
                if (direction != reversal.Direction)
                    return Result<CashReversalDto>.Failure(
                        "لا يمكن تغيير نوع المستند لسند عكس محفوظ.", ErrorCodes.ValidationError);
                if (request.PartyId != reversal.PartyId)
                    return Result<CashReversalDto>.Failure(
                        "لا يمكن تغيير الطرف لسند عكس محفوظ.", ErrorCodes.ValidationError);
                if (request.OriginalDocumentId != reversal.OriginalDocumentId)
                    return Result<CashReversalDto>.Failure(
                        "لا يمكن تغيير المستند الأصلي لسند عكس محفوظ.", ErrorCodes.ValidationError);
                if (request.CashBoxId != reversal.CashBoxId)
                    return Result<CashReversalDto>.Failure(
                        "لا يمكن تغيير الصندوق لسند عكس محفوظ.", ErrorCodes.ValidationError);

                // S-? (Minor #7 — توحيد الدلالة مع سندات القبض/الصرف: CustomerReceiptService.UpdateAsync
                // يمرّر القيمة المرسلة كما هي ⇒ null يمسح الطرف الثالث، ولا يُبقى القديم)
                var thirdPartyId = request.ThirdPartyId;
                var thirdPartyKind = request.ThirdPartyKind;

                var validation = await ValidateAsync(
                    direction, reversal.OriginalDocumentId, reversal.PartyId, request.Amount,
                    request.CashBoxId, request.PaymentMethod, request.OriginalInvoiceId,
                    thirdPartyId, thirdPartyKind,
                    existingThirdPartyId: reversal.ThirdPartyId, existingThirdPartyKind: reversal.ThirdPartyKind,
                    excludeReversalId: id, ct);
                if (validation.Error != null)
                    return Result<CashReversalDto>.Failure(validation.Error, validation.ErrorCode);

                var input = validation.Input!;
                reversal.Update(
                    amount: request.Amount,
                    paymentMethod: (PaymentMethod)request.PaymentMethod,
                    reversalDate: request.ReversalDate,
                    notes: request.Notes,
                    originalInvoiceId: input.InvoiceId,
                    thirdPartyId: input.ThirdPartyId,
                    thirdPartyKind: input.ThirdPartyKind);

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Cash reversal {Id} updated by User {UserId}", id, userId);
                var dto = (await BuildDtosAsync(new[] { reversal }, ct))[0];
                return Result<CashReversalDto>.Success(dto);
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating cash reversal {Id}: {Message}", id, ex.Message);
            return Result<CashReversalDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cash reversal {Id}", id);
            return Result<CashReversalDto>.Failure("حدث خطأ أثناء تحديث سند العكس");
        }
    }

    public async Task<Result> PostAsync(int id, int userId, CancellationToken ct = default)
    {
        try
        {
            var reversal = await _uow.CashReversals.FirstOrDefaultIgnoreFiltersAsync(r => r.Id == id, ct);
            if (reversal == null)
                return Result.Failure("سند العكس غير موجود", ErrorCodes.NotFound);

            if (reversal.Status != InvoiceStatus.Draft)
                return Result.Failure("فقط سندات العكس المسودة يمكن ترحيلها.", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                // تحقق أخير قبل الترحيل — قد تتغيّر المبالغ القابلة للعكس إذا رُحّل عكس آخر بعد حفظ المسودة
                var validation = await ValidateAsync(
                    reversal.Direction, reversal.OriginalDocumentId, reversal.PartyId, reversal.Amount,
                    reversal.CashBoxId, (byte)reversal.PaymentMethod, reversal.OriginalInvoiceId,
                    reversal.ThirdPartyId, reversal.ThirdPartyKind,
                    existingThirdPartyId: reversal.ThirdPartyId, existingThirdPartyKind: reversal.ThirdPartyKind,
                    excludeReversalId: reversal.Id, ct);
                if (validation.Error != null)
                    return Result.Failure(validation.Error, validation.ErrorCode);

                reversal.Post();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Cash reversal {Id} posted by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation posting cash reversal {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error posting cash reversal {Id}", id);
            return Result.Failure("حدث خطأ أثناء ترحيل سند العكس");
        }
    }

    public async Task<Result> CancelAsync(int id, int userId, CancellationToken ct = default)
    {
        try
        {
            var reversal = await _uow.CashReversals.FirstOrDefaultIgnoreFiltersAsync(r => r.Id == id, ct);
            if (reversal == null)
                return Result.Failure("سند العكس غير موجود", ErrorCodes.NotFound);

            if (reversal.Status == InvoiceStatus.Cancelled)
                return Result.Failure("سند العكس ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // RULE-N263: المُرحَّل لا يُلغى — يُعكس (ومنع السلسلة R-04-3 يمنع عكس سند عاكس)
            if (reversal.Status == InvoiceStatus.Posted)
                return Result.Failure(
                    "لا يمكن إلغاء سند عكس مُرحَّل — المُرحَّل يُعكس لا يُلغى.", ErrorCodes.InvalidOperation);

            return await _uow.ExecuteTransactionAsync<Result>(async () =>
            {
                reversal.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Cash reversal {Id} cancelled by User {UserId}", id, userId);
                return Result.Success();
            }, ct);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation cancelling cash reversal {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling cash reversal {Id}", id);
            return Result.Failure("حدث خطأ أثناء إلغاء سند العكس");
        }
    }

    // ═══════════════════════════════════════════════
    // Validation — البيت الواحد لقواعد R-04 / R-20 (RULE-N172)
    // ═══════════════════════════════════════════════

    private sealed record ValidatedInput(int? InvoiceId, int? ThirdPartyId, byte? ThirdPartyKind);

    private sealed record ValidationResult(string? Error, string? ErrorCode, ValidatedInput? Input);

    // نوع الطرف الثالث (R-12): 1 عميل · 2 مورد — نفس اصطلاح DirectCashDocumentsService/الـMock.
    private const byte ThirdPartyKindCustomer = 1;
    private const byte ThirdPartyKindSupplier = 2;

    private async Task<ValidationResult> ValidateAsync(
        CashReversalDirection direction,
        int originalDocumentId,
        int partyId,
        decimal amount,
        int cashBoxId,
        byte paymentMethod,
        int? originalInvoiceId,
        int? thirdPartyId,
        byte? thirdPartyKind,
        int? existingThirdPartyId,
        byte? existingThirdPartyKind,
        int? excludeReversalId,
        CancellationToken ct)
    {
        if (direction != CashReversalDirection.CustomerReceiptReversal &&
            direction != CashReversalDirection.SupplierPaymentReversal)
            return Fail("اتجاه سند العكس غير صالح.", ErrorCodes.ValidationError);

        if (amount <= 0m)
            return Fail("المبلغ يجب أن يكون أكبر من الصفر.", ErrorCodes.ValidationError);

        if (cashBoxId <= 0)
            return Fail("الصندوق مطلوب.", ErrorCodes.ValidationError);

        var cashBox = await _uow.CashBoxes.FirstOrDefaultAsync(b => b.Id == cashBoxId, ct);
        if (cashBox == null)
            return Fail("الصندوق غير موجود", ErrorCodes.NotFound);

        if (paymentMethod < 1 || paymentMethod > 4)
            return Fail("طريقة الدفع غير صالحة", ErrorCodes.ValidationError);

        if (originalDocumentId <= 0)
            return Fail("يرجى اختيار المستند الأصلي.", ErrorCodes.ValidationError);

        if (partyId <= 0)
            return Fail(
                direction == CashReversalDirection.CustomerReceiptReversal ? "العميل مطلوب." : "المورد مطلوب.",
                ErrorCodes.ValidationError);

        // Minor #8 — توحيد التحقق مع Direct/Mock: النوع (إن أُرسل) ∈ {1 عميل · 2 مورد} دائماً
        if (thirdPartyKind.HasValue &&
            thirdPartyKind.Value != ThirdPartyKindCustomer &&
            thirdPartyKind.Value != ThirdPartyKindSupplier)
            return Fail("الطرف الثالث غير موجود.", ErrorCodes.NotFound);

        int? normalizedThirdPartyId = null;
        byte? normalizedThirdPartyKind = null;
        if (thirdPartyId.HasValue)
        {
            if (thirdPartyId.Value <= 0)
                return Fail("الطرف الثالث غير صالح.", ErrorCodes.ValidationError);

            // Minor #8 — إن كان الطرف الثالث نفسه مرتبطاً سابقاً بالمستند ولم يتغير (نفس المعرّف والنوع)
            // يُقبل ولو صار غير نشط؛ وأي إنشاء/تغيير يشترط طرفاً نشطاً من النوع المحدد.
            bool unchangedThirdParty = existingThirdPartyId.HasValue
                && existingThirdPartyId.Value == thirdPartyId.Value
                && existingThirdPartyKind == thirdPartyKind;

            if (!unchangedThirdParty)
            {
                Customer? tpCustomer = null;
                Supplier? tpSupplier = null;

                if (!thirdPartyKind.HasValue || thirdPartyKind.Value == ThirdPartyKindCustomer)
                    tpCustomer = await _uow.Customers.FirstOrDefaultAsync(
                        c => c.Id == thirdPartyId.Value && c.IsActive, ct);
                if (!thirdPartyKind.HasValue || thirdPartyKind.Value == ThirdPartyKindSupplier)
                    tpSupplier = await _uow.Suppliers.FirstOrDefaultAsync(
                        s => s.Id == thirdPartyId.Value && s.IsActive, ct);

                if (tpCustomer == null && tpSupplier == null)
                    return Fail("الطرف الثالث غير موجود.", ErrorCodes.NotFound);
            }

            normalizedThirdPartyId = thirdPartyId.Value;
            normalizedThirdPartyKind = thirdPartyKind;
        }

        // ─── المستند الأصلي بحسب الاتجاه ───
        int sourcePartyId;
        decimal originalAmount;
        List<(int InvoiceId, decimal Allocated)> allocations;

        if (direction == CashReversalDirection.CustomerReceiptReversal)
        {
            var receipt = await _uow.CustomerReceipts.FirstOrDefaultIgnoreFiltersAsync(
                r => r.Id == originalDocumentId, ct, "Customer", "Applications");
            if (receipt == null)
                return await NotFoundOrReversalAsync(originalDocumentId, ct);

            if (receipt.Status == InvoiceStatus.Draft)
                return Fail("لا يمكن عكس مستند غير مُرحَّل — العكس يكون للمستندات المُرحَّلة فقط.", ErrorCodes.InvalidOperation);
            if (receipt.Status == InvoiceStatus.Cancelled)
                return Fail("لا يمكن عكس مستند ملغي.", ErrorCodes.InvalidOperation);
            if (receipt.Status != InvoiceStatus.Posted)
                return Fail("لا يمكن عكس هذا المستند.", ErrorCodes.InvalidOperation);

            sourcePartyId = receipt.CustomerId;
            originalAmount = receipt.Amount;
            allocations = receipt.Applications
                .GroupBy(a => a.SalesInvoiceId)
                .Select(g => (InvoiceId: g.Key, Allocated: FinancialRounding.Money(g.Sum(a => a.AppliedAmount))))
                .ToList();
        }
        else
        {
            var payment = await _uow.SupplierPayments.FirstOrDefaultIgnoreFiltersAsync(
                p => p.Id == originalDocumentId, ct, "Supplier", "Applications");
            if (payment == null)
                return await NotFoundOrReversalAsync(originalDocumentId, ct);

            if (payment.Status == InvoiceStatus.Draft)
                return Fail("لا يمكن عكس مستند غير مُرحَّل — العكس يكون للمستندات المُرحَّلة فقط.", ErrorCodes.InvalidOperation);
            if (payment.Status == InvoiceStatus.Cancelled)
                return Fail("لا يمكن عكس مستند ملغي.", ErrorCodes.InvalidOperation);
            if (payment.Status != InvoiceStatus.Posted)
                return Fail("لا يمكن عكس هذا المستند.", ErrorCodes.InvalidOperation);

            sourcePartyId = payment.SupplierId;
            originalAmount = payment.Amount;
            allocations = payment.Applications
                .GroupBy(a => a.PurchaseInvoiceId)
                .Select(g => (InvoiceId: g.Key, Allocated: FinancialRounding.Money(g.Sum(a => a.AppliedAmount))))
                .ToList();
        }

        if (sourcePartyId != partyId)
            return Fail(
                direction == CashReversalDirection.CustomerReceiptReversal
                    ? "المستند الأصلي لا يتبع العميل المحدد."
                    : "المستند الأصلي لا يتبع المورد المحدد.",
                ErrorCodes.ValidationError);

        // ─── Σ العكوس غير الملغاة للأصل (الفلتر العام يُسقط الملغى) — مع استثناء المسودة الجاري تعديلها/ترحيلها ───
        var existingReversals = await _uow.CashReversals.ToListAsync(
            r => r.Direction == direction && r.OriginalDocumentId == originalDocumentId,
            null, ct);
        var otherReversals = existingReversals
            .Where(r => !excludeReversalId.HasValue || r.Id != excludeReversalId.Value)
            .ToList();

        var reversedAmount = FinancialRounding.Money(otherReversals.Sum(r => r.Amount));
        var remaining = Math.Max(0m, FinancialRounding.Money(originalAmount - reversedAmount));
        if (amount > remaining)
            return Fail(RemainingExceededMessage(remaining), ErrorCodes.ValidationError);

        // ─── R-20: العكس المرتبط بالفاتورة — إلزامي إن كان للأصل تخصيص قابل للعكس على فاتورة ───
        int? chosenInvoiceId = null;
        if (allocations.Count > 0)
        {
            var invoiceRows = allocations
                .Select(a =>
                {
                    var reserved = FinancialRounding.Money(otherReversals
                        .Where(r => r.OriginalInvoiceId == a.InvoiceId)
                        .Sum(r => r.Amount));
                    return (a.InvoiceId, Reversible: Math.Max(0m, FinancialRounding.Money(a.Allocated - reserved)));
                })
                .ToList();

            if (invoiceRows.Any(x => x.Reversible > 0m))
            {
                if (!originalInvoiceId.HasValue || originalInvoiceId.Value <= 0)
                    return Fail("يرجى اختيار الفاتورة المرتبطة بالسند الأصلي.", ErrorCodes.ValidationError);

                var row = invoiceRows.FirstOrDefault(x => x.InvoiceId == originalInvoiceId.Value);
                if (row.InvoiceId == 0)
                    return Fail("الفاتورة المرتبطة بالسند الأصلي غير صالحة.", ErrorCodes.ValidationError);

                if (amount > row.Reversible)
                    return Fail(InvoiceRemainingExceededMessage(row.Reversible), ErrorCodes.ValidationError);

                chosenInvoiceId = row.InvoiceId;
            }
        }

        // G8-F1b: إرسال فاتورة مرتبطة بلا تخصيص قابل للعكس = رفض صريح لا تجاهل صامت (RULE‑N229)
        if (!chosenInvoiceId.HasValue && originalInvoiceId.HasValue && originalInvoiceId.Value > 0)
            return Fail("الفاتورة المرتبطة بالسند الأصلي غير صالحة للعكس.", ErrorCodes.ValidationError);

        return new ValidationResult(
            null, null,
            new ValidatedInput(chosenInvoiceId, normalizedThirdPartyId, normalizedThirdPartyKind));
    }

    private async Task<ValidationResult> NotFoundOrReversalAsync(int originalDocumentId, CancellationToken ct)
    {
        var isReversal = await _uow.CashReversals.AnyIgnoreFiltersAsync(r => r.Id == originalDocumentId, ct);
        return isReversal
            ? Fail("لا يمكن عكس مستند عاكس — العكس يكون للسندات الأصلية فقط.", ErrorCodes.InvalidOperation)
            : Fail("المستند الأصلي غير موجود", ErrorCodes.NotFound);
    }

    private static ValidationResult Fail(string error, string errorCode)
        => new(error, errorCode, null);

    private static string MoneyText(decimal value)
        => value.ToString("N2", CultureInfo.InvariantCulture);

    private static string RemainingExceededMessage(decimal remaining)
        => $"المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: {MoneyText(remaining)}).";

    /// <summary>نفس نص MockCashDocumentsDesktopService حرفياً (RULE-N167).</summary>
    private static string InvoiceRemainingExceededMessage(decimal remaining)
        => $"المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: {MoneyText(remaining)}).";

    // ═══════════════════════════════════════════════
    // DTO Mapping
    // ═══════════════════════════════════════════════

    private async Task<List<CashReversalDto>> BuildDtosAsync(
        IReadOnlyList<CashReversal> reversals, CancellationToken ct)
    {
        if (reversals.Count == 0)
            return new List<CashReversalDto>();

        var customerPartyIds = reversals
            .Where(r => r.Direction == CashReversalDirection.CustomerReceiptReversal)
            .Select(r => r.PartyId).Distinct().ToList();
        var supplierPartyIds = reversals
            .Where(r => r.Direction == CashReversalDirection.SupplierPaymentReversal)
            .Select(r => r.PartyId).Distinct().ToList();
        var cashBoxIds = reversals.Select(r => r.CashBoxId).Distinct().ToList();
        var receiptIds = reversals
            .Where(r => r.Direction == CashReversalDirection.CustomerReceiptReversal)
            .Select(r => r.OriginalDocumentId).Distinct().ToList();
        var paymentIds = reversals
            .Where(r => r.Direction == CashReversalDirection.SupplierPaymentReversal)
            .Select(r => r.OriginalDocumentId).Distinct().ToList();
        var salesInvoiceIds = reversals
            .Where(r => r.Direction == CashReversalDirection.CustomerReceiptReversal && r.OriginalInvoiceId.HasValue)
            .Select(r => r.OriginalInvoiceId!.Value).Distinct().ToList();
        var purchaseInvoiceIds = reversals
            .Where(r => r.Direction == CashReversalDirection.SupplierPaymentReversal && r.OriginalInvoiceId.HasValue)
            .Select(r => r.OriginalInvoiceId!.Value).Distinct().ToList();
        var thirdPartyIds = reversals
            .Where(r => r.ThirdPartyId.HasValue)
            .Select(r => r.ThirdPartyId!.Value).Distinct().ToList();

        var customerNames = new Dictionary<int, string>();
        if (customerPartyIds.Count > 0)
            customerNames = (await _uow.Customers.ToListAsync(
                c => customerPartyIds.Contains(c.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(c => c.Id, c => c.Name);

        var supplierNames = new Dictionary<int, string>();
        if (supplierPartyIds.Count > 0)
            supplierNames = (await _uow.Suppliers.ToListAsync(
                s => supplierPartyIds.Contains(s.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(s => s.Id, s => s.Name);

        var cashBoxNames = new Dictionary<int, string>();
        if (cashBoxIds.Count > 0)
            cashBoxNames = (await _uow.CashBoxes.ToListAsync(
                b => cashBoxIds.Contains(b.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(b => b.Id, b => b.Name);

        var receiptNos = new Dictionary<int, int>();
        if (receiptIds.Count > 0)
            receiptNos = (await _uow.CustomerReceipts.ToListAsync(
                r => receiptIds.Contains(r.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(r => r.Id, r => r.ReceiptNo);

        var paymentNos = new Dictionary<int, int>();
        if (paymentIds.Count > 0)
            paymentNos = (await _uow.SupplierPayments.ToListAsync(
                p => paymentIds.Contains(p.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(p => p.Id, p => p.PaymentNo);

        var salesInvoiceNos = new Dictionary<int, int>();
        if (salesInvoiceIds.Count > 0)
            salesInvoiceNos = (await _uow.SalesInvoices.ToListAsync(
                i => salesInvoiceIds.Contains(i.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(i => i.Id, i => i.InvoiceNo);

        var purchaseInvoiceNos = new Dictionary<int, int>();
        if (purchaseInvoiceIds.Count > 0)
            purchaseInvoiceNos = (await _uow.PurchaseInvoices.ToListAsync(
                i => purchaseInvoiceIds.Contains(i.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(i => i.Id, i => i.InvoiceNo);

        var thirdPartyCustomerNames = new Dictionary<int, string>();
        var thirdPartySupplierNames = new Dictionary<int, string>();
        if (thirdPartyIds.Count > 0)
        {
            thirdPartyCustomerNames = (await _uow.Customers.ToListAsync(
                c => thirdPartyIds.Contains(c.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(c => c.Id, c => c.Name);
            thirdPartySupplierNames = (await _uow.Suppliers.ToListAsync(
                s => thirdPartyIds.Contains(s.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(s => s.Id, s => s.Name);
        }

        return reversals.Select(r =>
        {
            bool isCustomerReversal = r.Direction == CashReversalDirection.CustomerReceiptReversal;

            string? partyName = isCustomerReversal
                ? customerNames.GetValueOrDefault(r.PartyId)
                : supplierNames.GetValueOrDefault(r.PartyId);

            string? originalNo = isCustomerReversal
                ? (receiptNos.TryGetValue(r.OriginalDocumentId, out var noReceipt) ? noReceipt.ToString(CultureInfo.InvariantCulture) : null)
                : (paymentNos.TryGetValue(r.OriginalDocumentId, out var noPayment) ? noPayment.ToString(CultureInfo.InvariantCulture) : null);

            string? invoiceNo = null;
            if (r.OriginalInvoiceId is int invoiceId)
            {
                if (isCustomerReversal && salesInvoiceNos.TryGetValue(invoiceId, out var salesNo))
                    invoiceNo = salesNo.ToString(CultureInfo.InvariantCulture);
                else if (!isCustomerReversal && purchaseInvoiceNos.TryGetValue(invoiceId, out var purchaseNo))
                    invoiceNo = purchaseNo.ToString(CultureInfo.InvariantCulture);
            }

            string? thirdPartyDisplay = null;
            if (r.ThirdPartyId is int tpId)
            {
                string? tpName = thirdPartyCustomerNames.GetValueOrDefault(tpId)
                                 ?? thirdPartySupplierNames.GetValueOrDefault(tpId);
                thirdPartyDisplay = tpName == null ? $"#{tpId}" : $"{tpName.Trim()} ({tpId})";
            }

            return new CashReversalDto(
                Id: r.Id,
                DocumentNo: r.DocumentNo,
                Direction: (byte)r.Direction,
                OriginalDocumentId: r.OriginalDocumentId,
                OriginalDocumentNo: originalNo,
                PartyId: r.PartyId,
                PartyName: partyName,
                OriginalInvoiceId: r.OriginalInvoiceId,
                InvoiceNo: invoiceNo,
                Amount: r.Amount,
                CashBoxId: r.CashBoxId,
                CashBoxName: cashBoxNames.GetValueOrDefault(r.CashBoxId),
                PaymentMethod: (byte)r.PaymentMethod,
                ReversalDate: r.ReversalDate,
                Notes: r.Notes,
                Status: (byte)r.Status,
                ThirdPartyId: r.ThirdPartyId,
                ThirdPartyKind: r.ThirdPartyKind,
                ThirdPartyDisplay: thirdPartyDisplay,
                CreatedAt: r.CreatedAt,
                PostedAt: r.PostedAt,
                PaymentMethodName: GetPaymentMethodName(r.PaymentMethod),
                StatusName: GetStatusName(r.Status));
        }).ToList();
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
