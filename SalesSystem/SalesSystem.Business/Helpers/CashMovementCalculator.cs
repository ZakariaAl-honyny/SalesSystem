using SalesSystem.Business.Interfaces;
using SalesSystem.Common.Enums;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;

namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لحركة النقد الموحّدة (D-07-2 — TASK-061، F-02/F-03، RULE-N169/N172).
/// يُستهلك من <c>CashBoxService.GetBalanceAsync</c> و<c>CashBoxService.GetMovementsAsync</c>
/// و<c>CashBoxReportService.GetCashBoxSummaryAsync</c> و<c>FinancialReportService.GetCashFlowReportAsync</c>.
/// <para>الحركات كلها تنتمي إلى صندوق (<c>CashBoxId != null</c>) — وعند عدم تمرير صندوق تُجمع كل الصناديق (فتتطابق النتائج مع مجموع ملخص الصناديق).</para>
/// <list type="bullet">
/// <item>داخل: فواتير بيع مرحّلة بـ<c>PaidAmount &gt; 0</c> · سندات قبض مرحّلة · استرداد مرتجع شراء نقدي (فاتورة الشراء نقدية فقط — Credit/Mixed مستثنيان — ومرتبطة بصندوق) · عكس سند صرف مورد مرحّل (T4 — قبض من المورد).</item>
/// <item>خارج: سندات صرف/دفعات موردين مرحّلة · مصروفات مرحّلة · فواتير شراء مرحّلة بـ<c>PaidAmount &gt; 0</c> · مردودات مرتجع بيع مرحّلة (فاتورة البيع نقدية فقط — Credit/Mixed مستثنيان — ومرتبطة بصندوق) = <c>max(0, TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount)</c> · عكس سند قبض عميل مرحّل (T3 — صرف للعميل).</item>
/// </list>
/// </summary>
public static class CashMovementCalculator
{
    // مجموعات العرض (تُستهلك في بنود تقرير التدفق النقدي)
    public const string ReceiptsGroup = "إيرادات سندات القبض";
    public const string SalesCollectionsGroup = "مبيعات نقدية";
    public const string PurchaseReturnRefundGroup = "استرداد مرتجع شراء";
    public const string SupplierPaymentsGroup = "مدفوعات للموردين";
    public const string PurchasePaymentsGroup = "مشتريات نقدية";
    public const string ExpensesGroup = "مصروفات";
    public const string SalesReturnRefundsGroup = "مردودات مرتجع البيع";
    public const string SupplierPaymentReversalsGroup = "عكس سندات الصرف";
    public const string CustomerReceiptReversalsGroup = "عكس سندات القبض";

    private static readonly string[] IncomeGroupOrder =
    {
        ReceiptsGroup, SalesCollectionsGroup, PurchaseReturnRefundGroup, SupplierPaymentReversalsGroup
    };

    private static readonly string[] ExpenseGroupOrder =
    {
        SupplierPaymentsGroup, PurchasePaymentsGroup, ExpensesGroup, SalesReturnRefundsGroup,
        CustomerReceiptReversalsGroup
    };

    /// <summary>
    /// TASK-084 — أثر سند العكس المُرحَّل على النقد (البيت الواحد للاتجاه — RULE-N172):
    /// T3 (عكس سند قبض عميل) = صرف للعميل ⇒ خارج نقدي · T4 (عكس سند صرف مورد) = قبض من المورد ⇒ داخل نقدي.
    /// </summary>
    public static (decimal CashIn, decimal CashOut) ReversalCashFlow(CashReversalDirection direction, decimal amount)
        => direction switch
        {
            CashReversalDirection.CustomerReceiptReversal => (0m, amount),
            CashReversalDirection.SupplierPaymentReversal => (amount, 0m),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "اتجاه سند العكس غير صالح.")
        };

    /// <summary>
    /// يحسب الرصيد الافتتاحي (صافي الحركات قبل <paramref name="from"/>) وحركة الفترة والرصيد الختامي
    /// للصندوق المحدد أو لكل الصناديق عند <paramref name="cashBoxId = null"/>.
    /// </summary>
    public static async Task<CashMovementSummary> ComputeAsync(
        IUnitOfWork uow, int? cashBoxId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(uow);

        var fromDate = from?.Date;
        var movements = await BuildMovementsAsync(uow, cashBoxId, to, ct);

        // ─── تجميع: ما قبل from = رصيد افتتاحي · من from حتى to = حركة الفترة ───
        var incomeByGroup = IncomeGroupOrder.ToDictionary(g => g, _ => 0m);
        var expenseByGroup = ExpenseGroupOrder.ToDictionary(g => g, _ => 0m);
        var opening = 0m;
        var totalIncome = 0m;
        var totalExpense = 0m;

        foreach (var movement in movements)
        {
            if (fromDate.HasValue && movement.Date < fromDate.Value)
            {
                opening += movement.CashIn - movement.CashOut;
                continue;
            }

            totalIncome += movement.CashIn;
            totalExpense += movement.CashOut;

            if (movement.CashIn != 0m && incomeByGroup.ContainsKey(movement.Group))
                incomeByGroup[movement.Group] += movement.CashIn;
            if (movement.CashOut != 0m && expenseByGroup.ContainsKey(movement.Group))
                expenseByGroup[movement.Group] += movement.CashOut;
        }

        var openingBalance = FinancialRounding.Money(opening);
        var totalIncomeRounded = FinancialRounding.Money(totalIncome);
        var totalExpenseRounded = FinancialRounding.Money(totalExpense);
        var netMovement = FinancialRounding.Money(totalIncomeRounded - totalExpenseRounded);
        var closingBalance = FinancialRounding.Money(openingBalance + netMovement);

        var incomeItems = IncomeGroupOrder
            .Where(g => incomeByGroup[g] != 0m)
            .Select(g => new CashFlowItemDto(g, FinancialRounding.Money(incomeByGroup[g])))
            .ToList();

        var expenseItems = ExpenseGroupOrder
            .Where(g => expenseByGroup[g] != 0m)
            .Select(g => new CashFlowItemDto(g, FinancialRounding.Money(expenseByGroup[g])))
            .ToList();

        return new CashMovementSummary(
            OpeningBalance: openingBalance,
            TotalIncome: totalIncomeRounded,
            TotalExpense: totalExpenseRounded,
            NetMovement: netMovement,
            ClosingBalance: closingBalance,
            IncomeItems: incomeItems,
            ExpenseItems: expenseItems);
    }

    /// <summary>
    /// G8-N2: قائمة حركات النقد **التفصيلية** للصندوق (أو كل الصناديق) للفترة [<paramref name="from"/>،
    /// <paramref name="to"/>] — تُبنى من <see cref="BuildMovementsAsync"/> نفسه الذي يبني منه
    /// <see cref="ComputeAsync"/>، فلا نسخة ثانية من المعادلات (RULE-N172). مجموع صافي القائمة حتى
    /// تاريخ اليوم = <c>CashBoxService.GetBalanceAsync</c>.
    /// </summary>
    public static async Task<IReadOnlyList<CashBoxMovementDto>> GetMovementsAsync(
        IUnitOfWork uow, int? cashBoxId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(uow);

        var fromDate = from?.Date;
        var movements = await BuildMovementsAsync(uow, cashBoxId, to, ct);

        return movements
            .Where(m => !fromDate.HasValue || m.Date >= fromDate.Value)
            .OrderBy(m => m.Date)
            .ThenBy(m => m.DocumentKind)
            .ThenBy(m => m.DocumentId)
            .Select(m => new CashBoxMovementDto(
                DocumentId: m.DocumentId,
                DocumentKind: m.DocumentKind,
                DocumentNo: m.DocumentNo,
                Group: m.Group,
                Date: m.Date,
                CashIn: FinancialRounding.Money(m.CashIn),
                CashOut: FinancialRounding.Money(m.CashOut),
                Notes: m.Notes,
                Status: (byte)InvoiceStatus.Posted))
            .ToList();
    }

    /// <summary>
    /// البيت الواحد لبناء الحركات من المصادر الثمانية (بعد إضافة سندات العكس — TASK-084) — يستهلكه <see cref="ComputeAsync"/> و
    /// <see cref="GetMovementsAsync"/> معاً (RULE-N169/N172).
    /// </summary>
    private static async Task<List<CashMovement>> BuildMovementsAsync(
        IUnitOfWork uow, int? cashBoxId, DateTime? to, CancellationToken ct)
    {
        DateTime? toExclusive = to.HasValue ? ReportDateRange.EndExclusive(to.Value) : null;
        DateOnly? toDateOnly = to.HasValue ? ReportDateRange.ToDateOnly(to.Value) : null;

        // ─── 1) داخل: فواتير بيع مرحّلة فيها PaidAmount > 0 و CashBoxId != null ───
        var salesInvoices = await uow.SalesInvoices.ToListAsync(
            si => si.Status == InvoiceStatus.Posted
               && si.PaidAmount > 0m
               && si.CashBoxId != null
               && (!cashBoxId.HasValue || si.CashBoxId == cashBoxId.Value)
               && (!toExclusive.HasValue || si.InvoiceDate < toExclusive.Value),
            null, ct);

        // ─── 2) داخل: سندات قبض العملاء المرحّلة ───
        var customerReceipts = await uow.CustomerReceipts.ToListAsync(
            r => r.Status == InvoiceStatus.Posted
              && (!cashBoxId.HasValue || r.CashBoxId == cashBoxId.Value)
              && (!toExclusive.HasValue || r.ReceiptDate < toExclusive.Value),
            null, ct);

        // ─── 3) خارج: سندات الصرف/دفعات الموردين المرحّلة ───
        var supplierPayments = await uow.SupplierPayments.ToListAsync(
            p => p.Status == InvoiceStatus.Posted
              && p.CashBoxId != null
              && (!cashBoxId.HasValue || p.CashBoxId == cashBoxId.Value)
              && (!toDateOnly.HasValue || p.PaymentDate <= toDateOnly.Value),
            null, ct);

        // ─── 4) خارج: المصروفات المرحّلة ───
        var expenses = await uow.Expenses.ToListAsync(
            e => e.Status == InvoiceStatus.Posted
              && (!cashBoxId.HasValue || e.CashBoxId == cashBoxId.Value)
              && (!toExclusive.HasValue || e.ExpenseDate < toExclusive.Value),
            null, ct);

        // ─── 5) خارج: فواتير شراء مرحّلة فيها PaidAmount > 0 و CashBoxId != null ───
        var purchaseInvoices = await uow.PurchaseInvoices.ToListAsync(
            pi => pi.Status == InvoiceStatus.Posted
               && pi.PaidAmount > 0m
               && pi.CashBoxId != null
               && (!cashBoxId.HasValue || pi.CashBoxId == cashBoxId.Value)
               && (!toDateOnly.HasValue || pi.InvoiceDate <= toDateOnly.Value),
            null, ct);

        // ─── 6) مردودات مرتجعات البيع المرحّلة — الصندوق من الفاتورة الأصلية ───
        var salesReturns = await uow.SalesReturns.ToListAsync(
            r => r.Status == InvoiceStatus.Posted
              && (!toExclusive.HasValue || r.ReturnDate < toExclusive.Value),
            null, ct, false, "SalesInvoice");

        // ─── 7) استرداد مرتجعات الشراء المرحّلة (اختياري متماثل) — الصندوق من الفاتورة الأصلية ───
        var purchaseReturns = await uow.PurchaseReturns.ToListAsync(
            r => r.Status == InvoiceStatus.Posted
              && (!toDateOnly.HasValue || r.ReturnDate <= toDateOnly.Value),
            null, ct, false, "PurchaseInvoice");

        // ─── 8) سندات العكس النقدي المرحّلة (TASK-084 — T3 صرف للعميل · T4 قبض من المورد) ───
        var cashReversals = await uow.CashReversals.ToListAsync(
            r => r.Status == InvoiceStatus.Posted
              && (!cashBoxId.HasValue || r.CashBoxId == cashBoxId.Value)
              && (!toDateOnly.HasValue || r.ReversalDate <= toDateOnly.Value),
            null, ct);

        var movements = new List<CashMovement>();

        foreach (var invoice in salesInvoices)
            movements.Add(new CashMovement(
                invoice.InvoiceDate.Date, SalesCollectionsGroup, invoice.PaidAmount, 0m,
                CashMovementDocumentKind.SalesInvoice, invoice.Id, invoice.InvoiceNo, invoice.Notes));

        foreach (var receipt in customerReceipts)
            movements.Add(new CashMovement(
                receipt.ReceiptDate.Date, ReceiptsGroup, receipt.Amount, 0m,
                CashMovementDocumentKind.CustomerReceipt, receipt.Id, receipt.ReceiptNo, receipt.Notes));

        foreach (var purchaseReturn in purchaseReturns)
        {
            var originalInvoice = purchaseReturn.PurchaseInvoice;
            // S-2 (Major #3): مردود المرتجع لا يُحتسب إلا إذا كانت الفاتورة الأصلية مرحّلة ونقدية وعلى صندوق مطابق
            // TASK-070 (قرار المالك): رد النقد التلقائي للفاتورة النقدية فقط — Credit/Mixed يُسوَّيان على الحساب
            if (originalInvoice == null
                || originalInvoice.Status != InvoiceStatus.Posted
                || originalInvoice.PaymentType is PaymentType.Credit or PaymentType.Mixed)
                continue;
            if (!originalInvoice.CashBoxId.HasValue)
                continue;
            if (cashBoxId.HasValue && originalInvoice.CashBoxId != cashBoxId.Value)
                continue;

            var refund = Math.Max(0m, PartyBalanceCalculator.PurchaseReturnNetAmount(purchaseReturn));
            movements.Add(new CashMovement(
                purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue), PurchaseReturnRefundGroup, refund, 0m,
                CashMovementDocumentKind.PurchaseReturn, purchaseReturn.Id, purchaseReturn.ReturnNo, purchaseReturn.Notes));
        }

        foreach (var payment in supplierPayments)
            movements.Add(new CashMovement(
                payment.PaymentDate.ToDateTime(TimeOnly.MinValue), SupplierPaymentsGroup, 0m, payment.Amount,
                CashMovementDocumentKind.SupplierPayment, payment.Id, payment.PaymentNo, payment.Notes));

        foreach (var expense in expenses)
            movements.Add(new CashMovement(
                expense.ExpenseDate.Date, ExpensesGroup, 0m, expense.Amount,
                CashMovementDocumentKind.Expense, expense.Id, expense.ExpenseNo, expense.Notes));

        foreach (var invoice in purchaseInvoices)
            movements.Add(new CashMovement(
                invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue), PurchasePaymentsGroup, 0m, invoice.PaidAmount,
                CashMovementDocumentKind.PurchaseInvoice, invoice.Id, invoice.InvoiceNo, invoice.Notes));

        foreach (var salesReturn in salesReturns)
        {
            var originalInvoice = salesReturn.SalesInvoice;
            // S-2 (Major #3): مردود المرتجع لا يُحتسب إلا إذا كانت الفاتورة الأصلية مرحّلة ونقدية وعلى صندوق مطابق
            // TASK-070 (قرار المالك): رد النقد التلقائي للفاتورة النقدية فقط — Credit/Mixed يُسوَّيان على الحساب
            if (originalInvoice == null
                || originalInvoice.Status != InvoiceStatus.Posted
                || originalInvoice.PaymentType is PaymentType.Credit or PaymentType.Mixed)
                continue;
            if (!originalInvoice.CashBoxId.HasValue)
                continue;
            if (cashBoxId.HasValue && originalInvoice.CashBoxId != cashBoxId.Value)
                continue;

            var refund = Math.Max(0m, PartyBalanceCalculator.SalesReturnNetAmount(salesReturn));
            movements.Add(new CashMovement(
                salesReturn.ReturnDate.Date, SalesReturnRefundsGroup, 0m, refund,
                CashMovementDocumentKind.SalesReturn, salesReturn.Id, salesReturn.ReturnNo, salesReturn.Notes));
        }

        foreach (var reversal in cashReversals)
        {
            var (cashIn, cashOut) = ReversalCashFlow(reversal.Direction, reversal.Amount);
            bool isSupplierReversal = reversal.Direction == CashReversalDirection.SupplierPaymentReversal;
            movements.Add(new CashMovement(
                reversal.ReversalDate.ToDateTime(TimeOnly.MinValue),
                isSupplierReversal ? SupplierPaymentReversalsGroup : CustomerReceiptReversalsGroup,
                cashIn, cashOut,
                isSupplierReversal
                    ? CashMovementDocumentKind.SupplierPaymentReversal
                    : CashMovementDocumentKind.CustomerReceiptReversal,
                reversal.Id, reversal.DocumentNo, reversal.Notes));
        }

        return movements;
    }

    private sealed record CashMovement(
        DateTime Date, string Group, decimal CashIn, decimal CashOut,
        CashMovementDocumentKind DocumentKind, int DocumentId, int DocumentNo, string? Notes);
}

/// <summary>ملخّص الحركة النقدية الموحّد (D-07-2) — بيت واحد لكل من الصندوق والتدفق النقدي.</summary>
public sealed record CashMovementSummary(
    decimal OpeningBalance,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal NetMovement,
    decimal ClosingBalance,
    IReadOnlyList<CashFlowItemDto> IncomeItems,
    IReadOnlyList<CashFlowItemDto> ExpenseItems);
