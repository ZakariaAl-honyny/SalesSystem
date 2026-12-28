using SalesSystem.Business.Interfaces;
using SalesSystem.Common.Enums;
using SalesSystem.DTO;
using SalesSystem.Models;

namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لرصيد الطرف من المستندات المرحّلة وكشوف الحساب (D-04 / D-07-3 — TASK-061، RULE-N169/N172):
/// <list type="bullet">
/// <item>العميل (مدين): <c>Σ Posted SalesInvoices (NetTotal − PaidAmount) − Σ Posted SalesReturns net − Σ Posted CustomerReceipts.Amount + Σ Posted CashReversals (CustomerReceiptReversal).Amount</c>.</item>
/// <item>المورد (دائن): <c>Σ Posted PurchaseInvoices (NetTotal − PaidAmount) − Σ Posted PurchaseReturns net − Σ Posted SupplierPayments.Amount + Σ Posted CashReversals (SupplierPaymentReversal).Amount</c> (سندات الصرف المرحّلة فقط).</item>
/// </list>
/// سندات القبض لا تُحدِّث <c>PaidAmount</c> على الفاتورة (الإثبات من <c>CustomerReceiptService</c>) فلا يوجد خصم مزدوج.
/// وبالمثل: <c>PurchaseInvoice.PaidAmount</c> المخزَّن = المدفوع عند إنشاء الفاتورة فقط (تخصيصات
/// <c>SupplierPaymentApplications</c> لا تُضاف إليه)، وسندات الصرف المرحّلة تُخصم مرة واحدة هنا — فلا احتساب مزدوج (B1/B2/TASK-081).
/// <para>TASK-084 (T3/T4): عكس سند قبض عميل = صرف للعميل فيزيد دينه (يُضاف للرصيد) · عكس سند صرف مورد = قبض من المورد
/// فيزيد ما لنا عنده (يُضاف للرصيد) — العكوس المُرحَّلة فقط، بنفس منطق السندات المرحّلة.</para>
/// </summary>
public static class PartyBalanceCalculator
{
    public const string OpeningBalanceDescription = "رصيد افتتاحي";
    public const string NoOutstandingBucket = "لا توجد مستحقات";

    /// <summary>صافي المرتجع — المصدر الواحد لصيغة المرتجع (D-07): <c>TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount</c>.</summary>
    public static decimal SalesReturnNetAmount(SalesReturn salesReturn)
        => FinancialRounding.Money(salesReturn.TotalAmount - salesReturn.ReturnedDiscountAmount + salesReturn.ReturnedChargeAmount);

    /// <summary>صافي مرتجع الشراء — نفس الصيغة على جهة المورد.</summary>
    public static decimal PurchaseReturnNetAmount(PurchaseReturn purchaseReturn)
        => FinancialRounding.Money(purchaseReturn.TotalAmount - purchaseReturn.ReturnedDiscountAmount + purchaseReturn.ReturnedChargeAmount);

    /// <summary>رصيد عميل واحد من المستندات المرحّلة (D-04/D-07).</summary>
    public static async Task<decimal> GetCustomerBalanceAsync(IUnitOfWork uow, int customerId, CancellationToken ct = default)
    {
        var balances = await GetCustomerBalancesAsync(uow, new[] { customerId }, ct);
        return balances.GetValueOrDefault(customerId, 0m);
    }

    /// <summary>أرصدة مجموعة عملاء بثلاث استعلامات فقط — لصفحات التقارير (CustomerService / D-04).</summary>
    public static async Task<Dictionary<int, decimal>> GetCustomerBalancesAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> customerIds, CancellationToken ct = default)
    {
        var ids = customerIds?.Distinct().ToList() ?? new List<int>();
        var result = ids.ToDictionary(id => id, _ => 0m);
        if (ids.Count == 0)
            return result;

        var invoices = await uow.SalesInvoices.ToListAsync(
            i => ids.Contains(i.CustomerId) && i.Status == InvoiceStatus.Posted, null, ct);
        var returns = await uow.SalesReturns.ToListAsync(
            r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
        var receipts = await uow.CustomerReceipts.ToListAsync(
            r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
        var reversals = await uow.CashReversals.ToListAsync(
            r => ids.Contains(r.PartyId)
                 && r.Direction == CashReversalDirection.CustomerReceiptReversal
                 && r.Status == InvoiceStatus.Posted, null, ct);

        foreach (var invoice in invoices)
            result[invoice.CustomerId] = result.GetValueOrDefault(invoice.CustomerId) + (invoice.NetTotal - invoice.PaidAmount);
        foreach (var salesReturn in returns)
            result[salesReturn.CustomerId] = result.GetValueOrDefault(salesReturn.CustomerId) - SalesReturnNetAmount(salesReturn);
        foreach (var receipt in receipts)
            result[receipt.CustomerId] = result.GetValueOrDefault(receipt.CustomerId) - receipt.Amount;
        // T3: عكس سند قبض عميل = صرف للعميل ⇒ يزيد دين العميل (عكس أثر سند القبض)
        foreach (var reversal in reversals)
            result[reversal.PartyId] = result.GetValueOrDefault(reversal.PartyId) + reversal.Amount;

        return result.ToDictionary(kv => kv.Key, kv => FinancialRounding.Money(kv.Value));
    }

    /// <summary>رصيد مورد واحد من المستندات المرحّلة (D-04/D-07).</summary>
    public static async Task<decimal> GetSupplierBalanceAsync(IUnitOfWork uow, int supplierId, CancellationToken ct = default)
    {
        var balances = await GetSupplierBalancesAsync(uow, new[] { supplierId }, ct);
        return balances.GetValueOrDefault(supplierId, 0m);
    }

    /// <summary>أرصدة مجموعة موردين بثلاث استعلامات فقط — مصدر الرصيد الموحّد لشاشات الموردين (D-04).</summary>
    public static async Task<Dictionary<int, decimal>> GetSupplierBalancesAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> supplierIds, CancellationToken ct = default)
    {
        var ids = supplierIds?.Distinct().ToList() ?? new List<int>();
        var result = ids.ToDictionary(id => id, _ => 0m);
        if (ids.Count == 0)
            return result;

        var invoices = await uow.PurchaseInvoices.ToListAsync(
            i => ids.Contains(i.SupplierId) && i.Status == InvoiceStatus.Posted, null, ct);
        var returns = await uow.PurchaseReturns.ToListAsync(
            r => ids.Contains(r.SupplierId) && r.Status == InvoiceStatus.Posted, null, ct);
        var payments = await uow.SupplierPayments.ToListAsync(
            p => ids.Contains(p.SupplierId) && p.Status == InvoiceStatus.Posted, null, ct);
        var reversals = await uow.CashReversals.ToListAsync(
            r => ids.Contains(r.PartyId)
                 && r.Direction == CashReversalDirection.SupplierPaymentReversal
                 && r.Status == InvoiceStatus.Posted, null, ct);

        foreach (var invoice in invoices)
            result[invoice.SupplierId] = result.GetValueOrDefault(invoice.SupplierId) + (invoice.NetTotal - invoice.PaidAmount);
        foreach (var purchaseReturn in returns)
            result[purchaseReturn.SupplierId] = result.GetValueOrDefault(purchaseReturn.SupplierId) - PurchaseReturnNetAmount(purchaseReturn);
        foreach (var payment in payments)
            result[payment.SupplierId] = result.GetValueOrDefault(payment.SupplierId) - payment.Amount;
        // T4: عكس سند صرف مورد = قبض من المورد ⇒ يزيد ما لنا عند المورّد (عكس أثر سند الصرف)
        foreach (var reversal in reversals)
            result[reversal.PartyId] = result.GetValueOrDefault(reversal.PartyId) + reversal.Amount;

        return result.ToDictionary(kv => kv.Key, kv => FinancialRounding.Money(kv.Value));
    }

    /// <summary>
    /// تقرير التقادم الموحّد (أرصدة + شرائح) لطرفي «العملاء» و«الموردين» — المصدر الوحيد لقاعدة التقادم:
    /// يستخدم نفس معادلة الرصيد الموحّدة ويوزّع الرصيد الحقيقي على الفواتير المرحّلة من الأقدم إلى الأحدث
    /// بخصم السندات/المرتجعات/الدفعات من الأقدم أولاً (FIFO) فيساوي مجموع الشرائح الرصيد الحقيقي.
    /// </summary>
    public static async Task<List<AgingReportDto>> BuildAgingReportAsync(
        IUnitOfWork uow, string partyType, int? partyId, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(uow);

        var isCustomers = string.Equals(partyType, "Customers", StringComparison.OrdinalIgnoreCase);
        var isSuppliers = string.Equals(partyType, "Suppliers", StringComparison.OrdinalIgnoreCase);
        if (!isCustomers && !isSuppliers)
            return new List<AgingReportDto>();

        var today = DateTime.Today;
        var rows = new List<AgingReportDto>();

        if (isCustomers)
        {
            // G8-F2: كل العملاء بلا فلتر IsActive — الطرف المعطَّل له مستندات قديمة فيظهر في التقادم
            // (نفس مجموعة «أرصدة العملاء» ونفس المعادلة؛ مصدر واحد لكل الأطراف).
            var customers = await uow.Customers.ToListAsync(
                c => !partyId.HasValue || c.Id == partyId.Value,
                null, ct, ignoreQueryFilters: true);

            if (customers.Count == 0)
                return rows;

            var ids = customers.Select(c => c.Id).ToList();
            var invoices = await uow.SalesInvoices.ToListAsync(
                i => ids.Contains(i.CustomerId) && i.Status == InvoiceStatus.Posted, null, ct);
            var returns = await uow.SalesReturns.ToListAsync(
                r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
            var receipts = await uow.CustomerReceipts.ToListAsync(
                r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
            var reversals = await uow.CashReversals.ToListAsync(
                r => ids.Contains(r.PartyId)
                     && r.Direction == CashReversalDirection.CustomerReceiptReversal
                     && r.Status == InvoiceStatus.Posted, null, ct);

            foreach (var customer in customers)
            {
                var openInvoices = invoices
                    .Where(i => i.CustomerId == customer.Id)
                    .OrderBy(i => i.InvoiceDate)
                    .ThenBy(i => i.Id)
                    .Select(i => (Date: i.InvoiceDate.Date, Open: i.NetTotal - i.PaidAmount))
                    .ToList();

                var credits = returns.Where(r => r.CustomerId == customer.Id).Sum(SalesReturnNetAmount)
                            + receipts.Where(r => r.CustomerId == customer.Id).Sum(r => r.Amount)
                            - reversals.Where(r => r.PartyId == customer.Id).Sum(r => r.Amount);

                rows.Add(BuildAgingRow(customer.Id, customer.Name, openInvoices, credits, today));
            }
        }
        else
        {
            // G8-F2: كل الموردين بلا فلتر IsActive — الطرف المعطَّل له مستندات قديمة فيظهر في التقادم
            // (نفس مجموعة «أرصدة الموردين» ونفس المعادلة؛ مصدر واحد لكل الأطراف).
            var suppliers = await uow.Suppliers.ToListAsync(
                s => !partyId.HasValue || s.Id == partyId.Value,
                null, ct, ignoreQueryFilters: true);

            if (suppliers.Count == 0)
                return rows;

            var ids = suppliers.Select(s => s.Id).ToList();
            var invoices = await uow.PurchaseInvoices.ToListAsync(
                i => ids.Contains(i.SupplierId) && i.Status == InvoiceStatus.Posted, null, ct);
            var returns = await uow.PurchaseReturns.ToListAsync(
                r => ids.Contains(r.SupplierId) && r.Status == InvoiceStatus.Posted, null, ct);
            var payments = await uow.SupplierPayments.ToListAsync(
                p => ids.Contains(p.SupplierId) && p.Status == InvoiceStatus.Posted, null, ct);
            var reversals = await uow.CashReversals.ToListAsync(
                r => ids.Contains(r.PartyId)
                     && r.Direction == CashReversalDirection.SupplierPaymentReversal
                     && r.Status == InvoiceStatus.Posted, null, ct);

            foreach (var supplier in suppliers)
            {
                var openInvoices = invoices
                    .Where(i => i.SupplierId == supplier.Id)
                    .OrderBy(i => i.InvoiceDate)
                    .ThenBy(i => i.Id)
                    .Select(i => (Date: i.InvoiceDate.ToDateTime(TimeOnly.MinValue), Open: i.NetTotal - i.PaidAmount))
                    .ToList();

                var credits = returns.Where(r => r.SupplierId == supplier.Id).Sum(PurchaseReturnNetAmount)
                            + payments.Where(p => p.SupplierId == supplier.Id).Sum(p => p.Amount)
                            - reversals.Where(r => r.PartyId == supplier.Id).Sum(r => r.Amount);

                rows.Add(BuildAgingRow(supplier.Id, supplier.Name, openInvoices, credits, today));
            }
        }

        return rows.OrderByDescending(r => r.TotalDue).ToList();
    }

    /// <summary>صف تقادم واحد: توزيع FIFO للسندات/المرتجعات/الدفعات على الفواتير من الأقدم أولاً — مجموع الشرائح = الرصيد الحقيقي.</summary>
    private static AgingReportDto BuildAgingRow(
        int partyId,
        string name,
        List<(DateTime Date, decimal Open)> openInvoicesOldestFirst,
        decimal creditsTotal,
        DateTime today)
    {
        var (buckets, _) = ComputeAgingBuckets(openInvoicesOldestFirst, creditsTotal, today);
        var totalBalance = FinancialRounding.Money(buckets.Sum());

        return new AgingReportDto(
            Name: name,
            TotalBalance: totalBalance,
            Current: buckets[0],
            Days1To30: buckets[1],
            Days31To60: buckets[2],
            Days61To90: buckets[3],
            Days90Plus: buckets[4],
            TotalDue: totalBalance,
            PartyId: partyId);
    }

    /// <summary>
    /// قاعدة التقادم الوحيدة (RULE-N169/N172): توزيع FIFO للائتمانات على الفواتير من الأقدم أولاً،
    /// ثم تجميع المتبقي في شرائح العمر عبر <see cref="AgingBucketIndex"/>.
    /// </summary>
    private static (decimal[] Buckets, int? OldestBucketIndex) ComputeAgingBuckets(
        List<(DateTime Date, decimal Open)> openInvoicesOldestFirst,
        decimal creditsTotal,
        DateTime today)
    {
        var buckets = new decimal[5];
        var remainingCredits = creditsTotal > 0m ? creditsTotal : 0m;
        int? oldestBucketIndex = null;

        foreach (var invoice in openInvoicesOldestFirst)
        {
            if (invoice.Open <= 0m)
                continue;

            var applied = Math.Min(invoice.Open, remainingCredits);
            if (applied > 0m)
                remainingCredits -= applied;

            var due = FinancialRounding.Money(invoice.Open - applied);
            if (due <= 0m)
                continue;

            var bucketIndex = AgingBucketIndex((today - invoice.Date.Date).Days);
            oldestBucketIndex ??= bucketIndex;
            buckets[bucketIndex] += due;
        }

        // تجاوز السندات/المرتجعات/الدفعات لرصيد الفواتير (دفع زائد) ⇒ الفارق السالب في «حالي»
        // حتى يبقى مجموع الشرائح مساوياً للرصيد الحقيقي الموحّد.
        if (remainingCredits > 0m)
            buckets[0] -= FinancialRounding.Money(remainingCredits);

        for (var i = 0; i < buckets.Length; i++)
            buckets[i] = FinancialRounding.Money(buckets[i]);

        return (buckets, oldestBucketIndex);
    }

    /// <summary>
    /// رصيد العملاء مع شريحة التقادم — يستهلك نفس قاعدة <see cref="BuildAgingReportAsync"/> الموحّدة:
    /// توزيع FIFO للسندات/المرتجعات على الفواتير من الأقدم، والشريحة من شريحة أقدم رصيد قائم.
    /// </summary>
    public static async Task<Dictionary<int, CustomerAgingInfo>> GetCustomerAgingAsync(
        IUnitOfWork uow, IReadOnlyCollection<int> customerIds, DateTime asOfDate, CancellationToken ct = default)
    {
        var ids = customerIds?.Distinct().ToList() ?? new List<int>();
        var result = new Dictionary<int, CustomerAgingInfo>();
        if (ids.Count == 0)
            return result;

        var invoices = await uow.SalesInvoices.ToListAsync(
            i => ids.Contains(i.CustomerId) && i.Status == InvoiceStatus.Posted, null, ct);
        var returns = await uow.SalesReturns.ToListAsync(
            r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
        var receipts = await uow.CustomerReceipts.ToListAsync(
            r => ids.Contains(r.CustomerId) && r.Status == InvoiceStatus.Posted, null, ct);
        var reversals = await uow.CashReversals.ToListAsync(
            r => ids.Contains(r.PartyId)
                 && r.Direction == CashReversalDirection.CustomerReceiptReversal
                 && r.Status == InvoiceStatus.Posted, null, ct);

        var today = asOfDate.Date;

        foreach (var customerId in ids)
        {
            var openInvoices = invoices
                .Where(i => i.CustomerId == customerId)
                .OrderBy(i => i.InvoiceDate)
                .ThenBy(i => i.Id)
                .Select(i => (Date: i.InvoiceDate.Date, Open: i.NetTotal - i.PaidAmount))
                .ToList();

            var credits = returns.Where(r => r.CustomerId == customerId).Sum(SalesReturnNetAmount)
                        + receipts.Where(r => r.CustomerId == customerId).Sum(r => r.Amount)
                        - reversals.Where(r => r.PartyId == customerId).Sum(r => r.Amount);

            var (buckets, oldestBucketIndex) = ComputeAgingBuckets(openInvoices, credits, today);
            var balance = FinancialRounding.Money(buckets.Sum());
            var bucket = oldestBucketIndex.HasValue
                ? AgingBucketLabel(oldestBucketIndex.Value)
                : NoOutstandingBucket;

            result[customerId] = new CustomerAgingInfo(balance, bucket);
        }

        return result;
    }

    /// <summary>كشف حساب العميل (D-07-3): فاتورة بيع ← مدفوع مع الفاتورة ← مرتجع بيع ← سند قبض + رصيد افتتاحي.</summary>
    public static async Task<List<AccountStatementDto>> BuildCustomerStatementAsync(
        IUnitOfWork uow, int customerId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromDate = from.Date;
        var toDate = to.Date;
        // G9-F1 (أداء): حدّ أعلى في الاستعلام (يشمل اليوم الأخير كاملاً) بدل جلب كل مستندات الطرف؛
        // تجميع ما قبل fromDate يبقى كما هو، والنتائج لا تتغيّر.
        var toExclusive = ReportDateRange.EndExclusive(to);
        var toDay = DateOnly.FromDateTime(toDate);

        var invoices = await uow.SalesInvoices.ToListAsync(
            i => i.CustomerId == customerId && i.Status == InvoiceStatus.Posted
                 && i.InvoiceDate < toExclusive, null, ct);
        var returns = await uow.SalesReturns.ToListAsync(
            r => r.CustomerId == customerId && r.Status == InvoiceStatus.Posted
                 && r.ReturnDate < toExclusive, null, ct);
        var receipts = await uow.CustomerReceipts.ToListAsync(
            r => r.CustomerId == customerId && r.Status == InvoiceStatus.Posted
                 && r.ReceiptDate < toExclusive, null, ct);
        var reversals = await uow.CashReversals.ToListAsync(
            r => r.PartyId == customerId
                 && r.Direction == CashReversalDirection.CustomerReceiptReversal
                 && r.Status == InvoiceStatus.Posted
                 && r.ReversalDate <= toDay, null, ct);

        var opening = 0m;
        foreach (var invoice in invoices.Where(i => i.InvoiceDate.Date < fromDate))
            opening += invoice.NetTotal - invoice.PaidAmount;
        foreach (var salesReturn in returns.Where(r => r.ReturnDate.Date < fromDate))
            opening -= SalesReturnNetAmount(salesReturn);
        foreach (var receipt in receipts.Where(r => r.ReceiptDate.Date < fromDate))
            opening -= receipt.Amount;
        foreach (var reversal in reversals.Where(r => r.ReversalDate.ToDateTime(TimeOnly.MinValue) < fromDate))
            opening += reversal.Amount;
        opening = FinancialRounding.Money(opening);

        var rows = new List<StatementRow>();
        if (opening != 0m)
        {
            rows.Add(new StatementRow(
                fromDate, -1, 0, OpeningBalanceDescription, string.Empty,
                Debit: opening > 0m ? opening : 0m,
                Credit: opening < 0m ? -opening : 0m));
        }

        bool InRange(DateTime date) => date.Date >= fromDate && date.Date <= toDate;

        foreach (var invoice in invoices.Where(i => InRange(i.InvoiceDate)))
        {
            rows.Add(new StatementRow(invoice.InvoiceDate, 0, invoice.Id, "فاتورة بيع",
                invoice.InvoiceNo.ToString(), invoice.NetTotal, 0m));
            if (invoice.PaidAmount > 0m)
                rows.Add(new StatementRow(invoice.InvoiceDate, 1, invoice.Id, "مدفوع مع الفاتورة",
                    invoice.InvoiceNo.ToString(), 0m, invoice.PaidAmount));
        }

        foreach (var salesReturn in returns.Where(r => InRange(r.ReturnDate)))
            rows.Add(new StatementRow(salesReturn.ReturnDate, 2, salesReturn.Id, "مرتجع بيع",
                salesReturn.ReturnNo.ToString(), 0m, SalesReturnNetAmount(salesReturn)));

        foreach (var receipt in receipts.Where(r => InRange(r.ReceiptDate)))
            rows.Add(new StatementRow(receipt.ReceiptDate, 3, receipt.Id, "سند قبض",
                receipt.ReceiptNo.ToString(), 0m, receipt.Amount));

        // T3: عكس سند قبض = صرف للعميل ⇒ مدين (يزيد دين العميل)
        foreach (var reversal in reversals.Where(r => InRange(r.ReversalDate.ToDateTime(TimeOnly.MinValue))))
            rows.Add(new StatementRow(reversal.ReversalDate.ToDateTime(TimeOnly.MinValue), 4, reversal.Id,
                "عكس سند قبض", reversal.DocumentNo.ToString(), reversal.Amount, 0m));

        return BuildStatement(rows, debitNormal: true);
    }

    /// <summary>كشف حساب المورد (D-07-3): فاتورة شراء ← مدفوع مع الفاتورة ← مرتجع شراء ← دفعة مورد مرحّلة + رصيد افتتاحي.</summary>
    public static async Task<List<AccountStatementDto>> BuildSupplierStatementAsync(
        IUnitOfWork uow, int supplierId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromDate = from.Date;
        var toDate = to.Date;
        var fromDay = DateOnly.FromDateTime(fromDate);
        var toDay = DateOnly.FromDateTime(toDate);

        // G9-F1 (أداء): حدّ أعلى في الاستعلام (يشمل اليوم الأخير) بدل جلب كل مستندات الطرف؛
        // تجميع ما قبل fromDay يبقى كما هو، والنتائج لا تتغيّر.
        var invoices = await uow.PurchaseInvoices.ToListAsync(
            i => i.SupplierId == supplierId && i.Status == InvoiceStatus.Posted
                 && i.InvoiceDate <= toDay, null, ct);
        var returns = await uow.PurchaseReturns.ToListAsync(
            r => r.SupplierId == supplierId && r.Status == InvoiceStatus.Posted
                 && r.ReturnDate <= toDay, null, ct);
        var payments = await uow.SupplierPayments.ToListAsync(
            p => p.SupplierId == supplierId && p.Status == InvoiceStatus.Posted
                 && p.PaymentDate <= toDay, null, ct);
        var reversals = await uow.CashReversals.ToListAsync(
            r => r.PartyId == supplierId
                 && r.Direction == CashReversalDirection.SupplierPaymentReversal
                 && r.Status == InvoiceStatus.Posted
                 && r.ReversalDate <= toDay, null, ct);

        var opening = 0m;
        foreach (var invoice in invoices.Where(i => i.InvoiceDate < fromDay))
            opening += invoice.NetTotal - invoice.PaidAmount;
        foreach (var purchaseReturn in returns.Where(r => r.ReturnDate < fromDay))
            opening -= PurchaseReturnNetAmount(purchaseReturn);
        foreach (var payment in payments.Where(p => p.PaymentDate < fromDay))
            opening -= payment.Amount;
        foreach (var reversal in reversals.Where(r => r.ReversalDate < fromDay))
            opening += reversal.Amount;
        opening = FinancialRounding.Money(opening);

        var rows = new List<StatementRow>();
        if (opening != 0m)
        {
            rows.Add(new StatementRow(
                fromDate, -1, 0, OpeningBalanceDescription, string.Empty,
                Debit: opening < 0m ? -opening : 0m,
                Credit: opening > 0m ? opening : 0m));
        }

        bool InRange(DateOnly date) => date >= fromDay && date <= toDay;

        foreach (var invoice in invoices.Where(i => InRange(i.InvoiceDate)))
        {
            var date = invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue);
            rows.Add(new StatementRow(date, 0, invoice.Id, "فاتورة شراء",
                invoice.InvoiceNo.ToString(), 0m, invoice.NetTotal));
            if (invoice.PaidAmount > 0m)
                rows.Add(new StatementRow(date, 1, invoice.Id, "مدفوع مع الفاتورة",
                    invoice.InvoiceNo.ToString(), invoice.PaidAmount, 0m));
        }

        foreach (var purchaseReturn in returns.Where(r => InRange(r.ReturnDate)))
            rows.Add(new StatementRow(purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue), 2, purchaseReturn.Id,
                "مرتجع شراء", purchaseReturn.ReturnNo.ToString(),
                PurchaseReturnNetAmount(purchaseReturn), 0m));

        foreach (var payment in payments.Where(p => InRange(p.PaymentDate)))
            rows.Add(new StatementRow(payment.PaymentDate.ToDateTime(TimeOnly.MinValue), 3, payment.Id,
                "دفعة مورد", payment.PaymentNo.ToString(), payment.Amount, 0m));

        // T4: عكس سند صرف = قبض من المورد ⇒ دائن (يزيد ما لنا عند المورّد)
        foreach (var reversal in reversals.Where(r => InRange(r.ReversalDate)))
            rows.Add(new StatementRow(reversal.ReversalDate.ToDateTime(TimeOnly.MinValue), 4, reversal.Id,
                "عكس سند صرف", reversal.DocumentNo.ToString(), 0m, reversal.Amount));

        return BuildStatement(rows, debitNormal: false);
    }

    /// <summary>فهرس شريحة التقادم: 0=حالي · 1=1-30 · 2=31-60 · 3=61-90 · 4=أكثر من 90.</summary>
    private static int AgingBucketIndex(int ageDays) => ageDays switch
    {
        <= 0 => 0,
        <= 30 => 1,
        <= 60 => 2,
        <= 90 => 3,
        _ => 4
    };

    private static string AgingBucketLabel(int bucketIndex) => bucketIndex switch
    {
        0 => "حالي",
        1 => "1-30 يوم",
        2 => "31-60 يوم",
        3 => "61-90 يوم",
        _ => "أكثر من 90 يوم"
    };

    /// <summary>
    /// ترتيب ثابت داخل اليوم (F-32): الرصيد الافتتاحي ← الفاتورة ← مدفوع مع الفاتورة ← المردود ← السند/الدفعة،
    /// ثم رصيد جارٍ: عميل = مدين − دائن · مورد = دائن − مدين.
    /// </summary>
    private static List<AccountStatementDto> BuildStatement(List<StatementRow> rows, bool debitNormal)
    {
        var ordered = rows
            .OrderBy(r => r.Date.Date)
            .ThenBy(r => r.Rank)
            .ThenBy(r => r.Sequence)
            .ToList();

        var result = new List<AccountStatementDto>(ordered.Count);
        var running = 0m;

        foreach (var row in ordered)
        {
            var debit = FinancialRounding.Money(row.Debit);
            var credit = FinancialRounding.Money(row.Credit);
            running = FinancialRounding.Money(running + (debitNormal ? debit - credit : credit - debit));
            result.Add(new AccountStatementDto(row.Date, row.Description, row.Reference, debit, credit, running, row.Sequence));
        }

        return result;
    }

    private sealed record StatementRow(
        DateTime Date,
        int Rank,
        int Sequence,
        string Description,
        string Reference,
        decimal Debit,
        decimal Credit);
}

/// <summary>لقطة تقادم عميل: الرصيد الحقيقي وشريحة أقدم فاتورة مرحّلة غير مسددة.</summary>
public sealed record CustomerAgingInfo(decimal CurrentBalance, string AgingBucket);
