using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة تقارير الصناديق النقدية — وهي أيضاً <b>بيت حركة النقد الموحّد في المحاكاة (D-07-2 — F-26/F-27)</b>:
/// نظير <c>CashMovementCalculator</c> في طبقة الأعمال، يستهلكه تقرير التدفق النقدي
/// (<see cref="MockFinancialReportDesktopService"/>) وملخص الصناديق (هنا) معاً — مصدر واحد لا نسختان (RULE-N169/N172).
/// <para>
/// داخل الصندوق: فواتير بيع مرحّلة بها <c>PaidAmount &gt; 0</c> و<c>CashBoxId != null</c> (تشمل المختلط) ·
/// سندات قبض مرحّلة · استرداد مرتجع شراء نقدي (الفاتورة الأصلية <b>مرحّلة ونقدية فقط</b> — غير آجلة ولا مختلطة — ولها صندوق).
/// </para>
/// <para>
/// خارج الصندوق: سندات صرف الموردين المرحّلة المرتبطة بصندوق · فواتير شراء مرحّلة بها <c>PaidAmount &gt; 0</c> و<c>CashBoxId != null</c> ·
/// المصروفات المرحّلة ·
/// مردودات مرتجعات البيع المرحّلة (الفاتورة الأصلية <b>مرحّلة ونقدية فقط</b> — غير آجلة ولا مختلطة — ولها صندوق) = <c>max(0, TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount)</c>.
/// </para>
/// <para>
/// R-1 (TASK-066): <c>SupplierPaymentDto</c> يحمل الآن <c>Status</c> و<c>CashBoxId</c> — فصارت دفعات الموردين
/// تُحسب بنفس شرط BLL (<c>CashMovementCalculator</c>): <c>Status == Posted</c> (2) و<c>CashBoxId != null</c>.
/// </para>
/// لا تلمس قاعدة البيانات ولا أي اتصال شبكي ولا ترمي استثناءً.
/// </summary>
public class MockCashBoxReportDesktopService : ICashBoxReportDesktopService
{
    /// <summary>المستند المرحّل فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    /// <summary>طريقة دفع آجلة (PaymentType.Credit = 2) — الفاتورة الآجلة لا تُحرّك نقداً.</summary>
    private const byte CreditPaymentType = 2;

    /// <summary>طريقة دفع مختلطة (PaymentType.Mixed = 3) — قرار المالك (TASK-070): رد النقد التلقائي عند المرتجع للفاتورة النقدية فقط؛ الآجل والمختلط يُسوَّيان على الحساب ولا يخرج نقد تلقائياً.</summary>
    private const byte MixedPaymentType = 3;

    private const string SummaryError = "حدث خطأ أثناء إنشاء ملخص الصناديق النقدية";

    // ─── مجموعات العرض (نفس ألفاظ CashMovementCalculator — D-07-2) ───
    internal const string ReceiptsGroup = "إيرادات سندات القبض";
    internal const string SalesCollectionsGroup = "مبيعات نقدية";
    internal const string PurchaseReturnRefundGroup = "استرداد مرتجع شراء";
    internal const string SupplierPaymentsGroup = "مدفوعات للموردين";
    internal const string PurchasePaymentsGroup = "مشتريات نقدية";
    internal const string ExpensesGroup = "مصروفات";
    internal const string SalesReturnRefundsGroup = "مردودات مرتجع البيع";

    // TASK-088 (Stage A): مجموعتا سندات العكس المرحّلة — T3 خارج نقدي (عكس الدائن) · T4 داخل نقدي (عكس المدين).
    internal const string CustomerReceiptReversalsGroup = "عكس سندات القبض";
    internal const string SupplierPaymentReversalsGroup = "عكس سندات الصرف";

    private static readonly string[] IncomeGroupOrder =
    {
        ReceiptsGroup, SalesCollectionsGroup, PurchaseReturnRefundGroup, SupplierPaymentReversalsGroup
    };

    private static readonly string[] ExpenseGroupOrder =
    {
        SupplierPaymentsGroup, PurchasePaymentsGroup, ExpensesGroup, SalesReturnRefundsGroup, CustomerReceiptReversalsGroup
    };

    /// <summary>ملخص الحركة النقدية الموحّد — نفس حقول <c>CashMovementSummary</c> في بيت طبقة الأعمال.</summary>
    internal sealed record CashMovementTotals(
        decimal OpeningBalance,
        decimal TotalIncome,
        decimal TotalExpense,
        decimal NetMovement,
        decimal ClosingBalance,
        IReadOnlyList<CashFlowItemDto> IncomeItems,
        IReadOnlyList<CashFlowItemDto> ExpenseItems);

    private sealed record CashMovement(DateTime Date, string Group, decimal CashIn, decimal CashOut);

    // ═══════════════════════════════════════════════
    // ملخص الصناديق النقدية حتى تاريخ محدد
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<CashBoxSummaryDto>>> GetCashBoxSummaryAsync(
        DateTime? asOfDate = null, CancellationToken ct = default)
    {
        try
        {
            var effectiveDate = (asOfDate ?? DateTime.Today).Date;

            var cashBoxes = MockData.CashBoxes;
            if (cashBoxes.Count == 0)
                return Task.FromResult(Result<IReadOnlyList<CashBoxSummaryDto>>.Success(
                    new List<CashBoxSummaryDto>()));

            // D-07-2 (F-03/F-27): ملخص كل صندوق من نفس مصدر حركة النقد الموحّد — يشمل المبيعات النقدية والمختلط
            var list = cashBoxes
                .Select(box =>
                {
                    var summary = Compute(box.Id, from: null, to: effectiveDate);
                    return new CashBoxSummaryDto(
                        box.Id,
                        CashBoxName(box.Id, box.Name),
                        summary.TotalIncome,
                        summary.TotalExpense,
                        summary.ClosingBalance);
                })
                .OrderByDescending(d => d.NetBalance)
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<CashBoxSummaryDto>>.Success(list));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<IReadOnlyList<CashBoxSummaryDto>>.Failure(SummaryError));
        }
    }

    // ═══════════════════════════════════════════════
    // بيت الحركة النقدية الموحّد — يستهلكه التدفق النقدي وملخص الصناديق
    // ═══════════════════════════════════════════════

    /// <summary>
    /// D-07-2 (F-02/F-03/F-26/F-27): يحسب الرصيد الافتتاحي (صافي الحركات قبل <paramref name="from"/> — لا صفر ثابت)
    /// وحركة الفترة [from, to] والرصيد الختامي للصندوق المحدد أو لكل الصناديق عند <paramref name="cashBoxId = null"/>.
    /// </summary>
    internal static CashMovementTotals Compute(int? cashBoxId, DateTime? from, DateTime? to)
    {
        var fromDate = from?.Date;
        var toDate = to?.Date;
        var movements = BuildMovements(cashBoxId, toDate);

        var incomeByGroup = IncomeGroupOrder.ToDictionary(g => g, _ => 0m);
        var expenseByGroup = ExpenseGroupOrder.ToDictionary(g => g, _ => 0m);
        decimal opening = 0m, totalIncome = 0m, totalExpense = 0m;

        foreach (var movement in movements)
        {
            if (fromDate.HasValue && movement.Date < fromDate.Value)
            {
                opening += movement.CashIn - movement.CashOut;
                continue;
            }

            totalIncome += movement.CashIn;
            totalExpense += movement.CashOut;

            if (movement.CashIn != 0m)
                incomeByGroup[movement.Group] += movement.CashIn;
            if (movement.CashOut != 0m)
                expenseByGroup[movement.Group] += movement.CashOut;
        }

        var openingBalance = Money(opening);
        var totalIncomeRounded = Money(totalIncome);
        var totalExpenseRounded = Money(totalExpense);
        var netMovement = Money(totalIncomeRounded - totalExpenseRounded);
        var closingBalance = Money(openingBalance + netMovement);

        var incomeItems = IncomeGroupOrder
            .Where(g => incomeByGroup[g] != 0m)
            .Select(g => new CashFlowItemDto(g, Money(incomeByGroup[g])))
            .ToList();

        var expenseItems = ExpenseGroupOrder
            .Where(g => expenseByGroup[g] != 0m)
            .Select(g => new CashFlowItemDto(g, Money(expenseByGroup[g])))
            .ToList();

        return new CashMovementTotals(
            OpeningBalance: openingBalance,
            TotalIncome: totalIncomeRounded,
            TotalExpense: totalExpenseRounded,
            NetMovement: netMovement,
            ClosingBalance: closingBalance,
            IncomeItems: incomeItems,
            ExpenseItems: expenseItems);
    }

    private static List<CashMovement> BuildMovements(int? cashBoxId, DateTime? toDate)
    {
        var movements = new List<CashMovement>();

        // ─── 1) داخل: فواتير بيع مرحّلة فيها PaidAmount > 0 ولها صندوق (تشمل المختلط) ───
        foreach (var invoice in MockData.Invoices
                     .Where(i => i.Status == Posted && i.PaidAmount > 0m && i.CashBoxId != null)
                     .Where(i => !cashBoxId.HasValue || i.CashBoxId == cashBoxId.Value)
                     .Where(i => !toDate.HasValue || i.InvoiceDate.Date <= toDate.Value))
        {
            movements.Add(new CashMovement(
                invoice.InvoiceDate.Date, SalesCollectionsGroup, Money(invoice.PaidAmount), 0m));
        }

        // ─── 2) داخل: سندات قبض العملاء المرحّلة ───
        foreach (var receipt in MockCustomerReceiptsData.Receipts
                     .Where(r => r.Status == Posted)
                     .Where(r => !cashBoxId.HasValue || r.CashBoxId == cashBoxId.Value)
                     .Where(r => !toDate.HasValue || r.ReceiptDate.Date <= toDate.Value))
        {
            movements.Add(new CashMovement(
                receipt.ReceiptDate.Date, ReceiptsGroup, Money(receipt.Amount), 0m));
        }

        // ─── 3) داخل: استرداد مرتجع شراء نقدي فقط (الفاتورة الأصلية غير آجلة ولا مختلطة ولها صندوق — TASK-070) ───
        foreach (var purchaseReturn in MockReturnsData.PurchaseReturns
                     .Where(r => r.Status == Posted)
                     .Where(r => !toDate.HasValue || r.ReturnDate.ToDateTime(TimeOnly.MinValue).Date <= toDate.Value))
        {
            var original = purchaseReturn.PurchaseInvoiceId is int purchaseInvoiceId
                ? MockPurchasesData.Purchases.FirstOrDefault(p => p.Id == purchaseInvoiceId)
                : null;

            // S-2 (Major #1): مردود المرتجع لا يُحتسب إلا إذا كانت الفاتورة الأصلية مرحّلة ونقدية فقط (غير آجلة ولا مختلطة — TASK-070) وعلى صندوق مطابق
            if (original is null
                || original.Status != Posted
                || original.PaymentType is CreditPaymentType or MixedPaymentType
                || original.CashBoxId is null)
                continue;
            if (cashBoxId.HasValue && original.CashBoxId != cashBoxId.Value)
                continue;

            var refund = Math.Max(0m, PurchaseReturnNetAmount(purchaseReturn));
            movements.Add(new CashMovement(
                purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue), PurchaseReturnRefundGroup, refund, 0m));
        }

        // ─── 4) خارج: سندات صرف الموردين المرحّلة المرتبطة بصندوق (R-1 — نفس شرط CashMovementCalculator) ───
        foreach (var payment in MockSupplierPaymentsData.Payments
                     .Where(p => p.Status == Posted && p.CashBoxId != null)
                     .Where(p => !cashBoxId.HasValue || p.CashBoxId == cashBoxId.Value)
                     .Where(p => !toDate.HasValue || p.PaymentDate.ToDateTime(TimeOnly.MinValue).Date <= toDate.Value))
        {
            movements.Add(new CashMovement(
                payment.PaymentDate.ToDateTime(TimeOnly.MinValue), SupplierPaymentsGroup, 0m, Money(payment.Amount)));
        }

        // ─── 5) خارج: فواتير شراء مرحّلة فيها PaidAmount > 0 ولها صندوق ───
        foreach (var invoice in MockPurchasesData.Purchases
                     .Where(p => p.Status == Posted && p.PaidAmount > 0m && p.CashBoxId != null)
                     .Where(p => !cashBoxId.HasValue || p.CashBoxId == cashBoxId.Value)
                     .Where(p => !toDate.HasValue || p.InvoiceDate.ToDateTime(TimeOnly.MinValue).Date <= toDate.Value))
        {
            movements.Add(new CashMovement(
                invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue), PurchasePaymentsGroup, 0m, Money(invoice.PaidAmount)));
        }

        // ─── 6) خارج: المصروفات المرحّلة ───
        foreach (var expense in MockExpensesData.Expenses
                     .Where(e => e.Status == Posted)
                     .Where(e => !cashBoxId.HasValue || e.CashBoxId == cashBoxId.Value)
                     .Where(e => !toDate.HasValue || e.ExpenseDate.Date <= toDate.Value))
        {
            movements.Add(new CashMovement(expense.ExpenseDate.Date, ExpensesGroup, 0m, Money(expense.Amount)));
        }

        // ─── 7) خارج: مردودات مرتجعات البيع المرحّلة (الفاتورة الأصلية نقدية فقط ولها صندوق — TASK-070) ───
        foreach (var salesReturn in MockReturnsData.SalesReturns
                     .Where(r => r.Status == Posted)
                     .Where(r => !toDate.HasValue || r.ReturnDate.Date <= toDate.Value))
        {
            var original = salesReturn.SalesInvoiceId is int salesInvoiceId
                ? MockData.Invoices.FirstOrDefault(i => i.Id == salesInvoiceId)
                : null;

            // S-2 (Major #1): مردود المرتجع لا يُحتسب إلا إذا كانت الفاتورة الأصلية مرحّلة ونقدية فقط (غير آجلة ولا مختلطة — TASK-070) وعلى صندوق مطابق
            if (original is null
                || original.Status != Posted
                || original.PaymentType is CreditPaymentType or MixedPaymentType
                || original.CashBoxId is null)
                continue;
            if (cashBoxId.HasValue && original.CashBoxId != cashBoxId.Value)
                continue;

            var refund = Math.Max(0m, SalesReturnNetAmount(salesReturn));
            movements.Add(new CashMovement(
                salesReturn.ReturnDate.Date, SalesReturnRefundsGroup, 0m, refund));
        }

        // ─── 8) سندات العكس المرحّلة (TASK-088 — T3 خارج · T4 داخل — نفس بيت العكس الواحد أدناه) ───
        foreach (var reversal in PostedReversalCashMovements(cashBoxId, toDate))
        {
            movements.Add(new CashMovement(
                reversal.Document.DocumentDate.Date, reversal.Group, reversal.CashIn, reversal.CashOut));
        }

        return movements;
    }

    // ═══════════════════════════════════════════════
    // سندات العكس المرحّلة (T3/T4) — بيت واحد يستهلكه الصندوق والتقارير (RULE-N169/N172 · TASK-088)
    // ═══════════════════════════════════════════════

    /// <summary>حركة نقدية ناتجة عن سند عكس مرحّل — اتجاهها ومجموعتها من القاعدة الواحدة أدناه.</summary>
    internal sealed record ReversalCashMovement(
        CashDocumentDto Document, string Group, decimal CashIn, decimal CashOut);

    /// <summary>سندات العكس المرحّلة (T3/T4) وحدها — المسودة/الملغاة لا تؤثّر في أي رقم.</summary>
    internal static IEnumerable<CashDocumentDto> PostedReversals()
        => MockCashDocumentsData.Reversals.Where(r => r.Status == Posted
            && r.Kind is CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal);

    /// <summary>
    /// حركات النقد لسندات العكس المرحّلة في صندوق واحد (أو كل الصناديق) حتى تاريخ محدد:
    /// <b>عكس سند قبض عميل (T3)</b> = صرف للعميل ⇒ <b>خارج نقدي</b> · <b>عكس سند صرف مورد (T4)</b> =
    /// قبض من المورد ⇒ <b>داخل نقدي</b>. المعادلة الواحدة هنا يستهلكها ملخّص/تدفق/حركات الصندوق
    /// فلا نسخة ثانية في أي ملف (<c>RULE-N172</c>).
    /// </summary>
    internal static IEnumerable<ReversalCashMovement> PostedReversalCashMovements(int? cashBoxId, DateTime? toDate)
    {
        DateTime? to = toDate?.Date;

        return PostedReversals()
            .Where(r => !cashBoxId.HasValue || r.CashBoxId == cashBoxId.Value)
            .Where(r => !to.HasValue || r.DocumentDate.Date <= to.Value)
            .Select(r => r.Kind == CashDocumentKind.CustomerReceiptReversal
                ? new ReversalCashMovement(r, CustomerReceiptReversalsGroup, 0m, Money(r.Amount))
                : new ReversalCashMovement(r, SupplierPaymentReversalsGroup, Money(r.Amount), 0m));
    }

    /// <summary>
    /// مجموع عكوس سندات القبض المرحّلة لعميل (T3) — عكس أثر سند القبض (الذي يُخصم من رصيد العميل)
    /// فيُضاف إلى رصيده المدين بنفس مقدار العكس (نفس دلالة <c>PartyBalanceCalculator</c> معكوسة الإشارة).
    /// </summary>
    internal static decimal PostedCustomerReceiptReversals(int customerId)
        => Money(PostedReversals()
            .Where(r => r.Kind == CashDocumentKind.CustomerReceiptReversal && r.PartyId == customerId)
            .Sum(r => r.Amount));

    /// <summary>
    /// مجموع عكوس سندات الصرف المرحّلة لمورد (T4) — عكس أثر سند الصرف (الذي يُخصم من رصيد المورد)
    /// فيُضاف إلى ما للمورد بنفس مقدار العكس.
    /// </summary>
    internal static decimal PostedSupplierPaymentReversals(int supplierId)
        => Money(PostedReversals()
            .Where(r => r.Kind == CashDocumentKind.SupplierPaymentReversal && r.PartyId == supplierId)
            .Sum(r => r.Amount));

    // ═══════════════════════════════════════════════
    // صيغ صافي المرتجع — نظير PartyBalanceCalculator في طبقة الأعمال (D-07)
    // ═══════════════════════════════════════════════

    /// <summary>صافي مرتجع البيع = <c>TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount</c> مقرَّباً منزلتين.</summary>
    internal static decimal SalesReturnNetAmount(SalesReturnDto salesReturn)
        => Money(salesReturn.TotalAmount - salesReturn.ReturnedDiscountAmount + salesReturn.ReturnedChargeAmount);

    /// <summary>صافي مرتجع الشراء = <c>TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount</c> مقرَّباً منزلتين.</summary>
    internal static decimal PurchaseReturnNetAmount(PurchaseReturnDto purchaseReturn)
        => Money(purchaseReturn.TotalAmount - purchaseReturn.ReturnedDiscountAmount + purchaseReturn.ReturnedChargeAmount);

    // ═══════════════════════════════════════════════
    // مخازن البيانات المساعدة
    // ═══════════════════════════════════════════════

    private static string CashBoxName(int cashBoxId, string? fallback)
    {
        var name = MockData.CashBoxes.FirstOrDefault(b => b.Id == cashBoxId)?.Name;
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        return !string.IsNullOrWhiteSpace(fallback) ? fallback! : "صندوق نقدي";
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
