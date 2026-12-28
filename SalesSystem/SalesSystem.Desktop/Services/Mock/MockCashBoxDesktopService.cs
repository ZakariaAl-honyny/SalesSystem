using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة الصناديق النقدية — تعيد بيانات من MockData.
/// <para>
/// أسماء المنفّذ تُختم هنا كما تختمها القاعدة الحقيقية في
/// <c>SalesDbContext.StampAuditUserNames</c>: <c>CreatedByUserName</c> عند الإضافة،
/// و<c>UpdatedByUserName</c> عند التعديل — من جلبة الواجهة عبر
/// <see cref="SalesSystem.Common.ICurrentUserProvider"/> (نفس مصدر الـBLL/EF).
/// </para>
/// </summary>
public class MockCashBoxDesktopService : ICashBoxDesktopService
{
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockCashBoxDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<Result<IReadOnlyList<CashBoxDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        IEnumerable<CashBoxDto> query = MockData.CashBoxes;

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        return Task.FromResult(Result<IReadOnlyList<CashBoxDto>>.Success(query.ToList().AsReadOnly()));
    }

    public Task<Result<CashBoxDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var box = MockData.CashBoxes.FirstOrDefault(c => c.Id == id);
        return box is null
            ? Task.FromResult(Result<CashBoxDto>.Failure("الصندوق النقدي غير موجود"))
            : Task.FromResult(Result<CashBoxDto>.Success(box));
    }

    // ── تكافؤ الرفض مع الـBLL (RULE-N167): المقارنة النصية في البيت الواحد StringExtensions.SameText ──
    // G8-R1 — الباك-إند يفحص عبر AnyAsync المفلتر بـIsActive (HasQueryFilter) ⇒ الاسم المحجوز لصندوق معطَّل يُعاد استخدامه
    private static bool _NameExists(string? name, int? exceptId)
        => !string.IsNullOrWhiteSpace(name) &&
           MockData.CashBoxes.Any(c => c.IsActive && c.Id != exceptId &&
               c.Name.SameText(name));

    public Task<Result<CashBoxDto>> CreateAsync(CreateCashBoxRequest r, CancellationToken ct = default)
    {
        // G8-R1 — الباك-إند هو المرجع (CashBoxService.CreateAsync:78-91 · RULE-N167):
        // تكرار الاسم على النشط فقط أولاً، ثم الرصيد الافتتاحي، ثم اسم الصندوق المطلوب (CashBox.Create)
        if (_NameExists(r.Name, null))
            return Task.FromResult(Result<CashBoxDto>.Failure("اسم الصندوق مستخدم بالفعل"));

        if (r.OpeningBalance > 0m)
            return Task.FromResult(Result<CashBoxDto>.Failure(
                "لا يمكن إنشاء صندوق برصيد افتتاحي — آلية استلام الرصيد غير متوفرة حالياً"));

        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<CashBoxDto>.Failure("اسم الصندوق مطلوب"));

        var nextId = MockData.CashBoxes.Count > 0 ? MockData.CashBoxes.Max(c => c.Id) + 1 : 1;

        var box = new CashBoxDto(
            Id: nextId,
            Name: r.Name,
            Description: r.Description,
            IsActive: true,
            CreatedByUserName: _currentUser.UserName
        );
        MockData.CashBoxes.Add(box);
        return Task.FromResult(Result<CashBoxDto>.Success(box));
    }

    public Task<Result<CashBoxDto>> UpdateAsync(int id, UpdateCashBoxRequest r, CancellationToken ct = default)
    {
        var existing = MockData.CashBoxes.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result<CashBoxDto>.Failure("الصندوق النقدي غير موجود"));

        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<CashBoxDto>.Failure("اسم الصندوق مطلوب"));

        if (_NameExists(r.Name, id))
            return Task.FromResult(Result<CashBoxDto>.Failure("اسم الصندوق مستخدم بالفعل"));

        var updated = existing with
        {
            Name = r.Name,
            Description = r.Description,
            // CreatedByUserName يبقى كما هو (لا يُعاد كتابته أبداً في التعديل)
            UpdatedByUserName = _currentUser.UserName
        };

        var index = MockData.CashBoxes.IndexOf(existing);
        MockData.CashBoxes[index] = updated;
        return Task.FromResult(Result<CashBoxDto>.Success(updated));
    }

    public Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockData.CashBoxes.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("الصندوق النقدي غير موجود"));

        // G8-N6 — تكافؤ مع حارس CashBoxService.DeactivateAsync (RULE-N167)
        if (!existing.IsActive)
            return Task.FromResult(Result.Failure("الصندوق النقدي معطّل بالفعل"));

        var index = MockData.CashBoxes.IndexOf(existing);
        MockData.CashBoxes[index] = existing with { IsActive = false };
        return Task.FromResult(Result.Success());
    }

    public Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockData.CashBoxes.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("الصندوق النقدي غير موجود"));

        // G8-N6 — تكافؤ مع حارس CashBoxService.RestoreAsync (نص «نشط بالفعل» الحرفي)
        if (existing.IsActive)
            return Task.FromResult(Result.Failure("الصندوق النقدي نشط بالفعل"));

        var index = MockData.CashBoxes.IndexOf(existing);
        MockData.CashBoxes[index] = existing with { IsActive = true };
        return Task.FromResult(Result.Success());
    }

    // التحويل بين الصناديق غير مدعوم في هذا الإصدار — يُرفض بنفس نص الوضع الحقيقي.
    public Task<Result> TransferAsync(CashTransferRequest request, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Failure(
            "التحويل بين الصناديق غير مدعوم في هذا الإصدار — لا يوجد مستند تحويل نقدية بين صندوقين"));
    }

    // ═══════════════════════════════════════════════════════════
    // G8-N2 — حركات الصندوق التفصيلية (تكافؤ RULE-N167/N173)
    // ═══════════════════════════════════════════════════════════

    /// <summary>المستند المرحّل فقط (Draft = 1 · Posted = 2 · Cancelled = 3) — نفس شرط CashMovementCalculator.</summary>
    private const byte PostedStatus = 2;

    /// <summary>فاتورة آجلة (PaymentType.Credit = 2) — لا تُحرّك نقداً.</summary>
    private const byte CreditPaymentType = 2;

    /// <summary>فاتورة مختلطة (PaymentType.Mixed = 3) — رد النقد التلقائي للمرتجع للفاتورة النقدية فقط (TASK-070).</summary>
    private const byte MixedPaymentType = 3;

    /// <summary>
    /// G8-N2: حركات الصندوق التفصيلية من **نفس** مصادر <see cref="MockCashBoxReportDesktopService"/>
    /// (نظير <c>CashMovementCalculator</c> في طبقة الأعمال): فواتير بيع/شراء مدفوعة · سندات قبض ·
    /// سندات صرف موردين · مصروفات · مردودات مرتجع بيع · استرداد مرتجع شراء — بنفس المجموعات ونفس
    /// صيغ صافي المرتجع من البيت الواحد (RULE-N169/N172). الصندوق غير الموجود يُرفض بنفس رسالة
    /// <see cref="GetByIdAsync"/> الحرفية. مجموع صافي القائمة حتى تاريخ اليوم = رصيد المحاكاة.
    /// </summary>
    public Task<Result<IReadOnlyList<CashBoxMovementDto>>> GetMovementsAsync(
        int cashBoxId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var box = MockData.CashBoxes.FirstOrDefault(c => c.Id == cashBoxId);
        if (box is null)
            return Task.FromResult(Result<IReadOnlyList<CashBoxMovementDto>>.Failure("الصندوق النقدي غير موجود"));

        DateTime? fromDate = from?.Date;
        DateTime? toDate = to?.Date;

        var movements = _BuildMovements(cashBoxId, toDate)
            .Where(m => !fromDate.HasValue || m.Date >= fromDate.Value)
            .OrderBy(m => m.Date)
            .ThenBy(m => m.DocumentKind)
            .ThenBy(m => m.DocumentId)
            .ToList();

        return Task.FromResult(Result<IReadOnlyList<CashBoxMovementDto>>.Success(movements));
    }

    /// <summary>
    /// بناء الحركات من المصادر السبعة نفسها التي يقرأها <see cref="MockCashBoxReportDesktopService"/>
    /// (ولا تُنسخ أسماء المجموعات ولا صيغ صافي المرتجع — تُستهلك من البيت الواحد).
    /// </summary>
    private static List<CashBoxMovementDto> _BuildMovements(int cashBoxId, DateTime? toDate)
    {
        var movements = new List<CashBoxMovementDto>();

        DateOnly? toDateOnly = toDate.HasValue ? DateOnly.FromDateTime(toDate.Value) : null;

        // ─── 1) داخل: فواتير بيع مرحّلة فيها PaidAmount > 0 وعلى الصندوق ───
        foreach (var invoice in MockData.Invoices
                     .Where(i => i.Status == PostedStatus
                              && i.PaidAmount > 0m
                              && i.CashBoxId == cashBoxId
                              && (!toDate.HasValue || i.InvoiceDate.Date <= toDate.Value)))
        {
            movements.Add(new CashBoxMovementDto(
                invoice.Id, CashMovementDocumentKind.SalesInvoice, invoice.InvoiceNo,
                MockCashBoxReportDesktopService.SalesCollectionsGroup, invoice.InvoiceDate.Date,
                MockInvoiceMath.Money(invoice.PaidAmount), 0m, invoice.Notes, PostedStatus));
        }

        // ─── 2) داخل: سندات قبض العملاء المرحّلة ───
        foreach (var receipt in MockCustomerReceiptsData.Receipts
                     .Where(r => r.Status == PostedStatus
                              && r.CashBoxId == cashBoxId
                              && (!toDate.HasValue || r.ReceiptDate.Date <= toDate.Value)))
        {
            movements.Add(new CashBoxMovementDto(
                receipt.Id, CashMovementDocumentKind.CustomerReceipt, receipt.ReceiptNo,
                MockCashBoxReportDesktopService.ReceiptsGroup, receipt.ReceiptDate.Date,
                MockInvoiceMath.Money(receipt.Amount), 0m, receipt.Notes, PostedStatus));
        }

        // ─── 3) داخل: استرداد مرتجع شراء نقدي فقط (الفاتورة الأصلية مرحّلة ونقدية وعلى الصندوق) ───
        foreach (var purchaseReturn in MockReturnsData.PurchaseReturns
                     .Where(r => r.Status == PostedStatus
                              && (!toDateOnly.HasValue || r.ReturnDate <= toDateOnly.Value)))
        {
            var original = purchaseReturn.PurchaseInvoiceId is int purchaseInvoiceId
                ? MockPurchasesData.Purchases.FirstOrDefault(p => p.Id == purchaseInvoiceId)
                : null;

            if (original is null
                || original.Status != PostedStatus
                || original.PaymentType is CreditPaymentType or MixedPaymentType
                || original.CashBoxId != cashBoxId)
                continue;

            var refund = Math.Max(0m, MockCashBoxReportDesktopService.PurchaseReturnNetAmount(purchaseReturn));
            movements.Add(new CashBoxMovementDto(
                purchaseReturn.Id, CashMovementDocumentKind.PurchaseReturn, purchaseReturn.ReturnNo,
                MockCashBoxReportDesktopService.PurchaseReturnRefundGroup,
                purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue),
                MockInvoiceMath.Money(refund), 0m, purchaseReturn.Notes, PostedStatus));
        }

        // ─── 4) خارج: سندات صرف الموردين المرحّلة المرتبطة بالصندوق ───
        foreach (var payment in MockSupplierPaymentsData.Payments
                     .Where(p => p.Status == PostedStatus
                              && p.CashBoxId == cashBoxId
                              && (!toDateOnly.HasValue || p.PaymentDate <= toDateOnly.Value)))
        {
            int.TryParse(payment.PaymentNo, out int paymentNo);
            movements.Add(new CashBoxMovementDto(
                payment.Id, CashMovementDocumentKind.SupplierPayment, paymentNo,
                MockCashBoxReportDesktopService.SupplierPaymentsGroup,
                payment.PaymentDate.ToDateTime(TimeOnly.MinValue),
                0m, MockInvoiceMath.Money(payment.Amount), payment.Notes, PostedStatus));
        }

        // ─── 5) خارج: فواتير شراء مرحّلة فيها PaidAmount > 0 وعلى الصندوق ───
        foreach (var invoice in MockPurchasesData.Purchases
                     .Where(p => p.Status == PostedStatus
                              && p.PaidAmount > 0m
                              && p.CashBoxId == cashBoxId
                              && (!toDateOnly.HasValue || p.InvoiceDate <= toDateOnly.Value)))
        {
            movements.Add(new CashBoxMovementDto(
                invoice.Id, CashMovementDocumentKind.PurchaseInvoice, invoice.InvoiceNo,
                MockCashBoxReportDesktopService.PurchasePaymentsGroup,
                invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue),
                0m, MockInvoiceMath.Money(invoice.PaidAmount), invoice.Notes, PostedStatus));
        }

        // ─── 6) خارج: المصروفات المرحّلة ───
        foreach (var expense in MockExpensesData.Expenses
                     .Where(e => e.Status == PostedStatus
                              && e.CashBoxId == cashBoxId
                              && (!toDate.HasValue || e.ExpenseDate.Date <= toDate.Value)))
        {
            movements.Add(new CashBoxMovementDto(
                expense.Id, CashMovementDocumentKind.Expense, expense.ExpenseNo,
                MockCashBoxReportDesktopService.ExpensesGroup, expense.ExpenseDate.Date,
                0m, MockInvoiceMath.Money(expense.Amount), expense.Notes, PostedStatus));
        }

        // ─── 7) خارج: مردودات مرتجعات البيع المرحّلة (الفاتورة الأصلية نقدية وعلى الصندوق) ───
        foreach (var salesReturn in MockReturnsData.SalesReturns
                     .Where(r => r.Status == PostedStatus
                              && (!toDate.HasValue || r.ReturnDate.Date <= toDate.Value)))
        {
            var original = salesReturn.SalesInvoiceId is int salesInvoiceId
                ? MockData.Invoices.FirstOrDefault(i => i.Id == salesInvoiceId)
                : null;

            if (original is null
                || original.Status != PostedStatus
                || original.PaymentType is CreditPaymentType or MixedPaymentType
                || original.CashBoxId != cashBoxId)
                continue;

            var refund = Math.Max(0m, MockCashBoxReportDesktopService.SalesReturnNetAmount(salesReturn));
            movements.Add(new CashBoxMovementDto(
                salesReturn.Id, CashMovementDocumentKind.SalesReturn, salesReturn.ReturnNo,
                MockCashBoxReportDesktopService.SalesReturnRefundsGroup, salesReturn.ReturnDate.Date,
                0m, MockInvoiceMath.Money(refund), salesReturn.Notes, PostedStatus));
        }

        // ─── 8) سندات العكس المرحّلة (TASK-088) — الاتجاه/المجموعة من بيت الحركة الواحد في تقارير الصندوق ───
        foreach (var reversal in MockCashBoxReportDesktopService.PostedReversalCashMovements(cashBoxId, toDate))
        {
            var document = reversal.Document;
            int.TryParse(document.DocumentNo, out int reversalNo);

            var documentKind = document.Kind == CashDocumentKind.CustomerReceiptReversal
                ? CashMovementDocumentKind.CustomerReceiptReversal
                : CashMovementDocumentKind.SupplierPaymentReversal;

            movements.Add(new CashBoxMovementDto(
                document.Id, documentKind, reversalNo, reversal.Group, document.DocumentDate.Date,
                MockInvoiceMath.Money(reversal.CashIn), MockInvoiceMath.Money(reversal.CashOut),
                document.Notes, PostedStatus));
        }

        return movements;
    }
}
