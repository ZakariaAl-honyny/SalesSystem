using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة التقارير المالية الباقية في V1 — أربعة تقارير فقط:
/// <b>قائمة الدخل</b> · <b>التدفق النقدي</b> ·
/// <b>كشف حساب العميل</b> · <b>كشف حساب المورد</b>.
/// </summary>
/// <remarks>
/// كل رقم هنا يُشتق من المستندات التشغيلية نفسها — فواتير البيع والشراء والمرتجعات والمصروفات
/// وسندات القبض ومدفوعات الموردين وصندوقها النقدي.
/// لا تلمس قاعدة البيانات ولا أي اتصال شبكي ولا ترمي استثناءً.
/// </remarks>
public class MockFinancialReportDesktopService : IFinancialReportDesktopService
{
    /// <summary>المستند المرحّل فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    // ─── تسميات قائمة الدخل (نفس صفوف FinancialReportService — D-07-1 / F-26) ───
    private const string RevenueCategory = "إيرادات";
    private const string CostCategory = "تكاليف";
    private const string ProfitCategory = "أرباح";
    private const string LossCategory = "خسائر";
    private const string GrossSalesLine = "إيرادات المبيعات";
    private const string SalesReturnsLine = "مرتجعات المبيعات";
    private const string NetRevenueLine = "صافي الإيرادات";
    private const string CogsLine = "تكلفة البضاعة المباعة";
    private const string ExpensesLine = "المصروفات";
    private const string NetProfitLine = "صافي الربح";
    private const string NetLossLine = "صافي الخسارة";

    // ─── تسميات كشوف الحساب (نفس ألفاظ PartyBalanceCalculator — D-07-3 / F-32) ───
    private const string OpeningBalanceDescription = "رصيد افتتاحي";
    private const string SalesInvoiceDescription = "فاتورة بيع";
    private const string PaidWithInvoiceDescription = "مدفوع مع الفاتورة";
    private const string SalesReturnDescription = "مرتجع بيع";
    private const string CustomerReceiptDescription = "سند قبض";
    private const string CustomerReceiptReversalDescription = "عكس سند قبض رقم";
    private const string PurchaseInvoiceDescription = "فاتورة شراء";
    private const string PurchaseReturnDescription = "مرتجع شراء";
    private const string SupplierPaymentDescription = "دفعة مورد";
    private const string SupplierPaymentReversalDescription = "عكس سند صرف رقم";

    // ─── رسائل عربية ───
    private const string DateRangeError = "تاريخ البداية يجب أن يكون قبل تاريخ النهاية";
    private const string InvalidCustomer = "معرف العميل غير صالح";
    private const string InvalidSupplier = "معرف المورد غير صالح";
    private const string IncomeStatementError = "تعذر تحميل قائمة الدخل. حاول مرة أخرى.";
    private const string CashFlowError = "تعذر تحميل تقرير التدفق النقدي. حاول مرة أخرى.";
    private const string CustomerStatementError = "تعذر تحميل كشف حساب العميل. حاول مرة أخرى.";
    private const string SupplierStatementError = "تعذر تحميل كشف حساب المورد. حاول مرة أخرى.";

    // ═══════════════════════════════════════════════
    // 1) قائمة الدخل — الصفوف الستة نفسها كـFinancialReportService (D-07-1 / F-26)
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<IncomeStatementDto>>> GetIncomeStatementAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            return Task.FromResult(Result<IReadOnlyList<IncomeStatementDto>>.Failure(DateRangeError));

        try
        {
            // إيرادات المبيعات = Σ NetTotal للفواتير المرحّلة (NetTotal = SubTotal − DiscountAmount + OtherCharges)
            var sales = MockData.Invoices
                .Where(i => i.Status == Posted)
                .Where(i => i.InvoiceDate.Date >= from.Date && i.InvoiceDate.Date <= to.Date)
                .ToList();
            var grossSales = Money(sales.Sum(i => i.NetTotal));

            // مرتجعات المبيعات net = Σ max(0, TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount)
            var salesReturns = MockReturnsData.SalesReturns
                .Where(r => r.Status == Posted)
                .Where(r => r.ReturnDate.Date >= from.Date && r.ReturnDate.Date <= to.Date)
                .ToList();
            var salesReturnsNet = Money(salesReturns
                .Sum(r => Math.Max(0m, MockCashBoxReportDesktopService.SalesReturnNetAmount(r))));
            var netRevenue = Money(grossSales - salesReturnsNet);

            // COGS = Σ (كمية × UnitCost) لسطور الفواتير المرحّلة − Σ (كمية المرتجع × تكلفة سطر الفاتورة الأصلي)
            var cogsSales = Money(sales.SelectMany(i => i.Items ?? Array.Empty<SalesInvoiceLineDto>()).Sum(LineCost));
            var cogsReturns = Money(salesReturns.SelectMany(SalesReturnLineCosts).Sum());
            var cogs = Money(cogsSales - cogsReturns);

            // المصروفات المرحّلة
            var expenses = Money(MockExpensesData.Expenses
                .Where(e => e.Status == Posted)
                .Where(e => e.ExpenseDate.Date >= from.Date && e.ExpenseDate.Date <= to.Date)
                .Sum(e => e.Amount));

            var netProfit = Money(netRevenue - cogs - expenses);

            var rows = new List<IncomeStatementDto>
            {
                new(RevenueCategory, GrossSalesLine, grossSales),
                new(RevenueCategory, SalesReturnsLine, -salesReturnsNet),
                new(RevenueCategory, NetRevenueLine, netRevenue),
                new(CostCategory, CogsLine, cogs),
                new(CostCategory, ExpensesLine, expenses),
                new(netProfit >= 0m ? ProfitCategory : LossCategory,
                    netProfit >= 0m ? NetProfitLine : NetLossLine,
                    Math.Abs(netProfit))
            };

            return Task.FromResult(Result<IReadOnlyList<IncomeStatementDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<IncomeStatementDto>>.Failure(IncomeStatementError));
        }
    }

    // ═══════════════════════════════════════════════
    // 2) التدفق النقدي — من بيت الحركة النقدية الموحّد في المحاكاة (D-07-2 / F-26)
    // ═══════════════════════════════════════════════
    public Task<Result<CashFlowReportDto>> GetCashFlowReportAsync(
        DateTime from, DateTime to, int? cashBoxId = null, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            return Task.FromResult(Result<CashFlowReportDto>.Failure(DateRangeError));

        try
        {
            // Minor #6: BLL لا يرفض صندوقاً غير موجود — CashMovementCalculator يصفّي بصمت فيعطي ملخصاً أصفاراً
            // RULE-N169: نفس الدالة التي يستهلكها ملخص الصناديق — رصيد افتتاحي محسوب لا صفر ثابت
            var summary = MockCashBoxReportDesktopService.Compute(cashBoxId, from, to);

            var report = new CashFlowReportDto(
                OpeningBalance: summary.OpeningBalance,
                TotalIncome: summary.TotalIncome,
                TotalExpense: summary.TotalExpense,
                NetCashFlow: summary.NetMovement,
                ClosingBalance: summary.ClosingBalance,
                IncomeItems: summary.IncomeItems.ToList(),
                ExpenseItems: summary.ExpenseItems.ToList());

            return Task.FromResult(Result<CashFlowReportDto>.Success(report));
        }
        catch
        {
            return Task.FromResult(Result<CashFlowReportDto>.Failure(CashFlowError));
        }
    }

    // ═══════════════════════════════════════════════
    // 3) كشف حساب العميل — نفس ترتيب PartyBalanceCalculator.BuildCustomerStatement (D-07-3 / F-32)
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<AccountStatementDto>>> GetAccountStatementAsync(
        int customerId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        // Minor #6: ترتيب الرفض كما في FinancialReportService — نطاق التاريخ أولاً ثم المعرّف
        if (from.Date > to.Date)
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(DateRangeError));

        if (customerId <= 0)
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(InvalidCustomer));

        try
        {
            // Minor #6: عميل بلا مستندات (أو معرّف غير موجود) = نجاح بقائمة فارغة كما يفعل BLL (لا «العميل غير موجود»)
            var fromDate = from.Date;
            var toDate = to.Date;

            var invoices = MockData.Invoices
                .Where(i => i.CustomerId == customerId && i.Status == Posted)
                .ToList();
            var returns = MockReturnsData.SalesReturns
                .Where(r => r.CustomerId == customerId && r.Status == Posted)
                .ToList();
            var receipts = MockCustomerReceiptsData.Receipts
                .Where(r => r.CustomerId == customerId && r.Status == Posted)
                .ToList();
            // TASK-088: عكوس سندات القبض المرحّلة (T3) لعميل الكشف — مدين (تعكس أثر سند القبض الدائن).
            var receiptReversals = MockCashBoxReportDesktopService.PostedReversals()
                .Where(r => r.Kind == CashDocumentKind.CustomerReceiptReversal && r.PartyId == customerId)
                .ToList();

            // ─── الرصيد الافتتاحي: صافي ما قبل from (مدين − دائن) ───
            decimal opening = 0m;
            foreach (var invoice in invoices.Where(i => i.InvoiceDate.Date < fromDate))
                opening += invoice.NetTotal - invoice.PaidAmount;
            foreach (var salesReturn in returns.Where(r => r.ReturnDate.Date < fromDate))
                opening -= MockCashBoxReportDesktopService.SalesReturnNetAmount(salesReturn);
            foreach (var receipt in receipts.Where(r => r.ReceiptDate.Date < fromDate))
                opening -= receipt.Amount;
            foreach (var reversal in receiptReversals.Where(r => r.DocumentDate.Date < fromDate))
                opening += reversal.Amount;
            opening = Money(opening);

            var rows = new List<StatementRow>();
            if (opening != 0m)
            {
                rows.Add(new StatementRow(
                    fromDate, -1, 0, OpeningBalanceDescription, string.Empty,
                    Debit: opening > 0m ? opening : 0m,
                    Credit: opening < 0m ? -opening : 0m));
            }

            bool InRange(DateTime date) => date.Date >= fromDate && date.Date <= toDate;

            // ─── مدين: فاتورة بيع ← دائن: مدفوع مع الفاتورة (إن وُجد) ───
            foreach (var invoice in invoices.Where(i => InRange(i.InvoiceDate)))
            {
                var invoiceRef = invoice.InvoiceNo.ToString();
                rows.Add(new StatementRow(invoice.InvoiceDate.Date, 0, invoice.Id,
                    SalesInvoiceDescription, invoiceRef, invoice.NetTotal, 0m));
                if (invoice.PaidAmount > 0m)
                    rows.Add(new StatementRow(invoice.InvoiceDate.Date, 1, invoice.Id,
                        PaidWithInvoiceDescription, invoiceRef, 0m, invoice.PaidAmount));
            }

            // ─── دائن: مرتجعات البيع المرحّلة net ───
            foreach (var salesReturn in returns.Where(r => InRange(r.ReturnDate)))
            {
                rows.Add(new StatementRow(salesReturn.ReturnDate.Date, 2, salesReturn.Id,
                    SalesReturnDescription, salesReturn.ReturnNo.ToString(),
                    0m, MockCashBoxReportDesktopService.SalesReturnNetAmount(salesReturn)));
            }

            // ─── دائن: سندات القبض المرحّلة ───
            foreach (var receipt in receipts.Where(r => InRange(r.ReceiptDate)))
            {
                rows.Add(new StatementRow(receipt.ReceiptDate.Date, 3, receipt.Id,
                    CustomerReceiptDescription, receipt.ReceiptNo.ToString(), 0m, receipt.Amount));
            }

            // ─── مدين: عكوس سندات القبض المرحّلة (TASK-088 — T3 صرف للعميل) ───
            foreach (var reversal in receiptReversals.Where(r => InRange(r.DocumentDate)))
            {
                rows.Add(new StatementRow(reversal.DocumentDate.Date, 4, reversal.Id,
                    $"{CustomerReceiptReversalDescription} {reversal.DocumentNo}", reversal.DocumentNo,
                    reversal.Amount, 0m));
            }

            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Success(
                BuildStatement(rows, debitNormal: true)));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(CustomerStatementError));
        }
    }

    // ═══════════════════════════════════════════════
    // 4) كشف حساب المورد — نفس ترتيب PartyBalanceCalculator.BuildSupplierStatement (D-07-3 / F-32)
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<AccountStatementDto>>> GetSupplierStatementAsync(
        int supplierId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        // Minor #6: ترتيب الرفض كما في FinancialReportService — نطاق التاريخ أولاً ثم المعرّف
        if (from.Date > to.Date)
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(DateRangeError));

        if (supplierId <= 0)
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(InvalidSupplier));

        try
        {
            // Minor #6: مورد بلا مستندات (أو معرّف غير موجود) = نجاح بقائمة فارغة كما يفعل BLL (لا «المورد غير موجود»)
            var fromDate = from.Date;
            var fromDay = DateOnly.FromDateTime(fromDate);
            var toDay = DateOnly.FromDateTime(to.Date);

            var invoices = MockPurchasesData.Purchases
                .Where(p => p.SupplierId == supplierId && p.Status == Posted)
                .ToList();
            var returns = MockReturnsData.PurchaseReturns
                .Where(r => r.SupplierId == supplierId && r.Status == Posted)
                .ToList();
            // R-1 (TASK-066): SupplierPaymentDto يحمل Status — تُحتسب السندات المرحّلة فقط (نفس شرط BLL: Status == Posted)
            var payments = MockSupplierPaymentsData.Payments
                .Where(p => p.SupplierId == supplierId && p.Status == Posted)
                .ToList();
            // TASK-088: عكوس سندات الصرف المرحّلة (T4) لمورد الكشف — دائن (تعكس أثر سند الصرف المدين).
            var paymentReversals = MockCashBoxReportDesktopService.PostedReversals()
                .Where(r => r.Kind == CashDocumentKind.SupplierPaymentReversal && r.PartyId == supplierId)
                .ToList();

            // ─── الرصيد الافتتاحي: صافي ما قبل from (دائن − مدين) ───
            decimal opening = 0m;
            foreach (var invoice in invoices.Where(p => p.InvoiceDate < fromDay))
                opening += invoice.NetTotal - invoice.PaidAmount;
            foreach (var purchaseReturn in returns.Where(r => r.ReturnDate < fromDay))
                opening -= MockCashBoxReportDesktopService.PurchaseReturnNetAmount(purchaseReturn);
            foreach (var payment in payments.Where(p => p.PaymentDate < fromDay))
                opening -= payment.Amount;
            foreach (var reversal in paymentReversals.Where(r => DateOnly.FromDateTime(r.DocumentDate.Date) < fromDay))
                opening += reversal.Amount;
            opening = Money(opening);

            var rows = new List<StatementRow>();
            if (opening != 0m)
            {
                rows.Add(new StatementRow(
                    fromDate, -1, 0, OpeningBalanceDescription, string.Empty,
                    Debit: opening < 0m ? -opening : 0m,
                    Credit: opening > 0m ? opening : 0m));
            }

            bool InRange(DateOnly date) => date >= fromDay && date <= toDay;

            // ─── دائن: فاتورة شراء ← مدين: مدفوع مع الفاتورة (إن وُجد) ───
            foreach (var invoice in invoices.Where(p => InRange(p.InvoiceDate)))
            {
                var date = invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue);
                var invoiceRef = invoice.InvoiceNo.ToString();
                rows.Add(new StatementRow(date, 0, invoice.Id,
                    PurchaseInvoiceDescription, invoiceRef, 0m, invoice.NetTotal));
                if (invoice.PaidAmount > 0m)
                    rows.Add(new StatementRow(date, 1, invoice.Id,
                        PaidWithInvoiceDescription, invoiceRef, invoice.PaidAmount, 0m));
            }

            // ─── مدين: مرتجعات الشراء المرحّلة net ───
            foreach (var purchaseReturn in returns.Where(r => InRange(r.ReturnDate)))
            {
                rows.Add(new StatementRow(purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue), 2, purchaseReturn.Id,
                    PurchaseReturnDescription, purchaseReturn.ReturnNo.ToString(),
                    MockCashBoxReportDesktopService.PurchaseReturnNetAmount(purchaseReturn), 0m));
            }

            // ─── مدين: دفعات الموردين ───
            foreach (var payment in payments.Where(p => InRange(p.PaymentDate)))
            {
                rows.Add(new StatementRow(payment.PaymentDate.ToDateTime(TimeOnly.MinValue), 3, payment.Id,
                    SupplierPaymentDescription, payment.PaymentNo, payment.Amount, 0m));
            }

            // ─── دائن: عكوس سندات الصرف المرحّلة (TASK-088 — T4 قبض من المورد) ───
            foreach (var reversal in paymentReversals.Where(r => InRange(DateOnly.FromDateTime(r.DocumentDate.Date))))
            {
                rows.Add(new StatementRow(reversal.DocumentDate.Date, 4, reversal.Id,
                    $"{SupplierPaymentReversalDescription} {reversal.DocumentNo}", reversal.DocumentNo,
                    0m, reversal.Amount));
            }

            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Success(
                BuildStatement(rows, debitNormal: false)));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<AccountStatementDto>>.Failure(SupplierStatementError));
        }
    }

    // ═══════════════════════════════════════════════
    // بناء الكشف: ترتيب ثابت داخل اليوم (F-32) — الرصيد الافتتاحي ← الفاتورة ← مدفوع مع الفاتورة ← المرتجع ← السند/الدفعة
    // ═══════════════════════════════════════════════

    private sealed record StatementRow(
        DateTime Date,
        int Rank,
        int Sequence,
        string Description,
        string Reference,
        decimal Debit,
        decimal Credit);

    /// <summary>رصيد جارٍ لكل كشف: العميل مدين − دائن · المورد دائن − مدين (طبيعة الحساب من الطرف — نفس PartyBalanceCalculator).</summary>
    private static List<AccountStatementDto> BuildStatement(List<StatementRow> rows, bool debitNormal)
    {
        var ordered = rows
            .OrderBy(r => r.Date.Date)
            .ThenBy(r => r.Rank)
            .ThenBy(r => r.Sequence)
            .ToList();

        var result = new List<AccountStatementDto>(ordered.Count);
        decimal running = 0m;

        foreach (var row in ordered)
        {
            var debit = Money(row.Debit);
            var credit = Money(row.Credit);
            running = Money(running + (debitNormal ? debit - credit : credit - debit));
            result.Add(new AccountStatementDto(row.Date, row.Description, row.Reference, debit, credit, running, row.Sequence));
        }

        return result;
    }

    // ═══════════════════════════════════════════════
    // تكلفة البضاعة — من تكلفة السطر أو من تكلفة وحدة الصنف (D-01 / F-17/F-18)
    // ═══════════════════════════════════════════════

    /// <summary>
    /// تكلفة سطر بيع = كمية السطر × UnitCost (من السطر، وإلا سعر تكلفة وحدة الصنف في بيانات التجربة).
    /// توثيق (Minor #7): بذور سطور البيع تحمل <c>UnitCost = 0</c> وسقط جدول <c>ProductPrices</c> (TASK-021)
    /// فلا سعر مرجعي ثانٍ — السقوط إلى <c>ProductUnits.CostPrice</c> هو نفس قيمة D-01 عند الإنشاء الحقيقي.
    /// </summary>
    private static decimal LineCost(SalesInvoiceLineDto line)
        => LineUnitCost(line) * line.Quantity;

    private static decimal LineUnitCost(SalesInvoiceLineDto line)
        => line.UnitCost > 0m ? line.UnitCost : UnitCostOf(line.ProductId, line.ProductUnitId);

    /// <summary>
    /// تكلفة سطور مرتجع البيع = كمية كل بند × <b>تكلفة وحدة سطر الفاتورة الأصلية</b> (D-07-1):
    /// الربط بالبند الأصلي من <see cref="MockSalesReturnLineLinks"/>، وإن لم يُطابَق يُستخدم سعر تكلفة وحدة الصنف.
    /// </summary>
    private static IEnumerable<decimal> SalesReturnLineCosts(SalesReturnDto salesReturn)
    {
        var items = salesReturn.Items ?? Array.Empty<SalesReturnItemDto>();
        if (items.Count == 0)
            yield break;

        var invoice = salesReturn.SalesInvoiceId is int invoiceId
            ? MockData.Invoices.FirstOrDefault(i => i.Id == invoiceId)
            : null;
        var lines = invoice?.Items ?? Array.Empty<SalesInvoiceLineDto>();

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            int lineId = lines.Count > 0 ? MockSalesReturnLineLinks.LineIdAt(salesReturn, i, lines) : 0;
            var originalLine = lineId > 0 ? lines.FirstOrDefault(l => l.Id == lineId) : null;

            var unitCost = originalLine is not null
                ? LineUnitCost(originalLine)
                : UnitCostOf(item.ProductId, item.ProductUnitId);

            yield return unitCost * item.Quantity;
        }
    }

    private static decimal UnitCostOf(int productId, int productUnitId)
    {
        var unit = MockData.ProductUnits.FirstOrDefault(u => u.Id == productUnitId && u.ProductId == productId)
                   ?? MockData.ProductUnits.FirstOrDefault(u => u.ProductId == productId && u.IsBaseUnit);
        return unit?.CostPrice ?? 0m;
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
