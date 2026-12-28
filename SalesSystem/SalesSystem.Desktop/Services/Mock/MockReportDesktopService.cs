using System.Globalization;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using InventoryTxType = SalesSystem.Common.Enums.InventoryTransactionType;
using RefType = SalesSystem.Common.Enums.InventoryReferenceType;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة تقارير المبيعات والمشتريات والمخزون — تُشتق كل الأرقام من مخازن بيانات التجربة:
/// <c>MockData.Invoices</c> و<c>MockPurchasesData.Purchases</c> (المستندات وسطورها)،
/// <c>MockReturnsData</c> (المرتجعات)، <c>MockInventoryData</c> (الدفعات والتسويات)،
/// <c>MockData.Products/ProductUnits/Warehouses/Customers</c>، <c>MockSuppliersData</c>
/// و<c>MockSupplierPaymentsData</c>.
/// </summary>
/// <remarks>
/// الفلترة بنفس دلالة طبقة الأعمال: المستند المرحّل فقط (Posted = 2)، النطاقات الزمنية شاملة،
/// والنتيجة الفارغة تُعيد قائمة فارغة بنجاح لا <c>null</c>.
/// لا تلمس قاعدة البيانات ولا أي اتصال شبكي ولا ترمي استثناءً.
/// </remarks>
public class MockReportDesktopService : IReportDesktopService
{
    /// <summary>المستند المرحّل فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    private const string DateRangeError = "تاريخ البداية يجب أن يكون قبل تاريخ النهاية";
    private const string Uncategorized = "غير مصنف";
    private const string DefaultWarehouseName = "المخزن الرئيسي";
    private const string DefaultUnitName = "وحدة";
    private const string NoValue = "-";
    private const string SystemUser = "النظام";

    private const string SalesReturnType = "مبيعات";
    private const string PurchaseReturnType = "مشتريات";
    private const string SalesMovement = "مبيعات";
    private const string PurchaseMovement = "مشتريات";
    private const string SalesReturnMovement = "مرتجع مبيعات";
    private const string PurchaseReturnMovement = "مرتجع مشتريات";
    private const string AdjustmentMovement = "تسوية";
    // G7-R1 (RULE-N167): النصوص حرفياً كـ ReportRepository.GetInventoryTransactionTypeArabic:1417-1423
    private const string TransferOutMovement = "تحويل خارج";
    private const string TransferInMovement = "تحويل داخل";
    private const string CountMovement = "جرد";
    private const string DamageMovement = "تلف";
    private const string OpeningBalanceMovement = "رصيد افتتاحي";
    private const string InternalIssueMovement = "صرف داخلي";
    private const string InternalReceiptMovement = "إيراد داخلي";

    private const string SalesError = "حدث خطأ أثناء جلب تقرير المبيعات";
    private const string PurchasesError = "حدث خطأ أثناء جلب تقرير المشتريات";
    private const string StockError = "حدث خطأ أثناء جلب تقرير المخزون";
    private const string CustomerBalancesError = "حدث خطأ أثناء جلب أرصدة العملاء";
    private const string SupplierBalancesError = "حدث خطأ أثناء جلب أرصدة الموردين";
    private const string MovementsError = "حدث خطأ أثناء جلب تقرير حركة المنتجات";
    private const string LowStockError = "حدث خطأ أثناء جلب تقرير المخزون المنخفض";
    private const string ExpiredError = "حدث خطأ أثناء جلب تقرير المنتجات منتهية الصلاحية";
    private const string StockBalanceError = "حدث خطأ أثناء جلب تقرير أرصدة المخزون";
    private const string WarehouseMovementsError = "حدث خطأ أثناء جلب تقرير حركة المستودعات";
    private const string DetailedLedgerError = "حدث خطأ أثناء جلب دفتر حركة المخزون التفصيلي";
    private const string ReturnsError = "حدث خطأ أثناء جلب تقرير المرتجعات";
    private const string AgingError = "حدث خطأ أثناء جلب تقرير الأعمار";
    // G8-F2 (F2) — نفس نص رفض ReportService.GetAgingReportAsync:243 حرفياً (RULE-N167)
    private const string UnknownPartyTypeError = "نوع الطرف غير معروف — القيم المقبولة: العملاء (Customers) أو الموردون (Suppliers)";
    private const string ThresholdDaysError = "عدد الأيام يجب أن تكون صفراً أو أكثر";

    // ═══════════════════════════════════════════════
    // 1) تقرير المبيعات
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<SalesReportDto>>> GetSalesAsync(
        DateTime? from = null, DateTime? to = null, int? customerId = null, CancellationToken ct = default)
    {
        // F-14 (Minor #5): نفس رفض DirectReportService — التصفية حسب العميل غير مدعومة في العقد الحقيقي
        if (customerId.HasValue)
            return Task.FromResult(Result<IReadOnlyList<SalesReportDto>>.Failure(
                "تصفية تقرير المبيعات حسب العميل غير مدعومة حالياً"));

        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<SalesReportDto>>.Failure(DateRangeError));

        try
        {
            var rows = MockData.Invoices
                .Where(i => i.Status == Posted)
                .Where(i => !from.HasValue || i.InvoiceDate.Date >= from.Value.Date)
                .Where(i => !to.HasValue || i.InvoiceDate.Date <= to.Value.Date)
                .OrderByDescending(i => i.InvoiceDate)
                .ThenByDescending(i => i.InvoiceNo)
                .Select(i => new SalesReportDto(
                    InvoiceDate: i.InvoiceDate.Date,
                    Id: i.Id,
                    InvoiceNo: i.InvoiceNo,   // G6-M8 (RULE-N254): رقم الفاتورة الحقيقي بجانب المعرّف
                    CustomerName: i.CustomerName,
                    SubTotal: Money(i.SubTotal),
                    DiscountAmount: Money(i.DiscountAmount),
                    TotalAmount: Money(i.NetTotal),
                    PaidAmount: Money(MockCustomerReceiptsData.EffectivePaid(i)),
                    DueAmount: Money(MockCustomerReceiptsData.EffectiveRemaining(i)))
                {
                    // G6-F2 — نظير ReportRepository.GetSalesReportAsync:127: رقم العميل الحقيقي (RULE-N254)
                    CustomerId = i.CustomerId
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<SalesReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<SalesReportDto>>.Failure(SalesError));
        }
    }

    // ═══════════════════════════════════════════════
    // 2) تقرير المشتريات
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<PurchaseReportDto>>> GetPurchasesAsync(
        DateTime? from = null, DateTime? to = null, int? supplierId = null, CancellationToken ct = default)
    {
        // F-14 (Minor #5): نفس رفض DirectReportService — التصفية حسب المورد غير مدعومة في العقد الحقيقي
        if (supplierId.HasValue)
            return Task.FromResult(Result<IReadOnlyList<PurchaseReportDto>>.Failure(
                "تصفية تقرير المشتريات حسب المورد غير مدعومة حالياً"));

        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<PurchaseReportDto>>.Failure(DateRangeError));

        try
        {
            // TASK-081 — المدفوع/المتبقي الفعليان لكل فاتورة = المخزَّن عند الإنشاء + سندات الصرف
            // المرحّلة المرتبطة بها (بيت الحساب الواحد MockSupplierPaymentsData — نظير ReportRepository/BLL).
            var rows = MockPurchasesData.Purchases
                .Where(p => p.Status == Posted)
                .Select(p => new { Purchase = p, Date = p.InvoiceDate.ToDateTime(TimeOnly.MinValue).Date })
                .Where(x => !from.HasValue || x.Date >= from.Value.Date)
                .Where(x => !to.HasValue || x.Date <= to.Value.Date)
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Purchase.InvoiceNo)
                .Select(x => new PurchaseReportDto(
                    InvoiceDate: x.Date,
                    Id: x.Purchase.Id,
                    InvoiceNo: x.Purchase.InvoiceNo,
                    SupplierName: x.Purchase.SupplierName,
                    SubTotal: Money(x.Purchase.SubTotal),
                    DiscountAmount: Money(x.Purchase.DiscountAmount),
                    TotalAmount: Money(x.Purchase.NetTotal),
                    PaidAmount: Money(MockSupplierPaymentsData.EffectivePaid(x.Purchase)),
                    DueAmount: Money(MockSupplierPaymentsData.EffectiveRemaining(x.Purchase)))
                {
                    // G5-R5b (D-5): رقم المورد الحقيقي كما في ReportRepository.GetPurchasesReportAsync (RULE-N254)
                    SupplierId = x.Purchase.SupplierId
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<PurchaseReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<PurchaseReportDto>>.Failure(PurchasesError));
        }
    }

    // ═══════════════════════════════════════════════
    // 3) تقرير المخزون
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<StockReportDto>>> GetStockReportAsync(
        int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            var rows = BuildStockRows()
                .Where(r => !warehouseId.HasValue || r.WarehouseId == warehouseId.Value)
                .OrderBy(r => r.WarehouseName)
                .ThenBy(r => r.ProductName)
                .Select(r => new StockReportDto(
                    ProductId: r.ProductId,
                    ProductName: r.ProductName,
                    CategoryName: r.CategoryName,
                    UnitName: r.UnitName,
                    WarehouseName: r.WarehouseName,
                    CurrentStock: Qty(r.Quantity),
                    ReorderLevel: ReorderLevelOf(r.ProductId),
                    PurchasePrice: Money(r.UnitCost),
                    TotalValue: r.TotalValue))
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<StockReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<StockReportDto>>.Failure(StockError));
        }
    }

    // ═══════════════════════════════════════════════
    // 4) أرصدة العملاء — نفس معادلة ReportRepository/PartyBalanceCalculator (D-07 / F-28)
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<CustomerBalanceReportDto>>> GetCustomerBalancesAsync(
        int? customerId = null, CancellationToken ct = default)
    {
        try
        {
            // Σ Posted SalesInvoices (NetTotal − PaidAmount) − Σ Posted SalesReturns net − Σ Posted CustomerReceipts.Amount
            var postedSales = MockData.Invoices
                .Where(i => i.Status == Posted)
                .ToList();
            var postedReturns = MockReturnsData.SalesReturns
                .Where(r => r.Status == Posted)
                .ToList();
            var postedReceipts = MockCustomerReceiptsData.Receipts
                .Where(r => r.Status == Posted)
                .ToList();

            var rows = MockData.Customers
                .Where(c => !customerId.HasValue || c.Id == customerId.Value)
                .OrderBy(c => c.Name)
                .Select(c =>
                {
                    // TASK-088: عكس سند القبض المرحّل (T3) يعكس أثر سند القبض (الخصم) ⇒ يُضاف للرصيد المدين.
                    var balance = Money(
                        postedSales.Where(i => i.CustomerId == c.Id).Sum(i => i.NetTotal - i.PaidAmount)
                        - postedReturns.Where(r => r.CustomerId == c.Id)
                            .Sum(MockCashBoxReportDesktopService.SalesReturnNetAmount)
                        - postedReceipts.Where(r => r.CustomerId == c.Id).Sum(r => r.Amount)
                        + MockCashBoxReportDesktopService.PostedCustomerReceiptReversals(c.Id));

                    return new CustomerBalanceReportDto(
                        PartyId: c.Id,
                        Name: c.Name,
                        Phone: c.Phone,
                        GroupName: null,
                        CurrentBalance: balance,
                        CreditLimit: Money(c.CreditLimit),
                        BalanceStatus: CustomerFinancialBalanceDto.ResolveBalanceStatus(balance, Money(c.CreditLimit)));
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<CustomerBalanceReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<CustomerBalanceReportDto>>.Failure(CustomerBalancesError));
        }
    }

    // ═══════════════════════════════════════════════
    // 5) أرصدة الموردين — نفس معادلة ReportRepository/PartyBalanceCalculator (D-07 / F-28)
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<SupplierBalanceReportDto>>> GetSupplierBalancesAsync(
        int? supplierId = null, CancellationToken ct = default)
    {
        try
        {
            // Σ Posted PurchaseInvoices (NetTotal − PaidAmount) − Σ Posted PurchaseReturns net − Σ Posted SupplierPayments.Amount
            var postedPurchases = MockPurchasesData.Purchases.Where(p => p.Status == Posted).ToList();
            var postedReturns = MockReturnsData.PurchaseReturns.Where(r => r.Status == Posted).ToList();
            // R-1 (TASK-066): SupplierPaymentDto يحمل Status — تُحتسب السندات المرحّلة فقط (نفس شرط BLL: Status == Posted)
            var payments = MockSupplierPaymentsData.Payments.Where(p => p.Status == Posted).ToList();

            var rows = MockSuppliersData.Suppliers
                .Where(s => !supplierId.HasValue || s.Id == supplierId.Value)
                .OrderBy(s => s.Name)
                .Select(s =>
                {
                    var supplierPurchases = postedPurchases.Where(p => p.SupplierId == s.Id).ToList();
                    var totalPurchases = Money(supplierPurchases.Sum(p => p.NetTotal));
                    var unpaidPurchases = Money(supplierPurchases.Sum(p => p.NetTotal - p.PaidAmount));
                    var totalReturns = Money(postedReturns
                        .Where(r => r.SupplierId == s.Id)
                        .Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount));
                    // TASK-088: عكس سند الصرف المرحّل (T4) يعكس أثر الدفعة (الخصم) ⇒ يُخصم من صافي المدفوعات.
                    var paidToSupplier = Money(payments
                        .Where(p => p.SupplierId == s.Id)
                        .Sum(p => p.Amount));
                    var reversedPayments = MockCashBoxReportDesktopService.PostedSupplierPaymentReversals(s.Id);
                    var totalPayments = Money(paidToSupplier - reversedPayments);
                    var debit = Money(totalReturns + totalPayments);

                    // الرصيد الحالي = Σ(NetTotal − PaidAmount) − المرتجعات − صافي المدفوعات (المستندات المرحّلة فقط)
                    var currentBalance = Money(unpaidPurchases - totalReturns - totalPayments);

                    return new SupplierBalanceReportDto(
                        SupplierId: s.Id,
                        SupplierName: s.Name,
                        OpeningBalance: 0m,
                        TotalPurchases: totalPurchases,
                        TotalReturns: totalReturns,
                        TotalPayments: totalPayments,
                        TotalDebit: debit,
                        CurrentBalance: currentBalance);
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<SupplierBalanceReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<SupplierBalanceReportDto>>.Failure(SupplierBalancesError));
        }
    }

    // ═══════════════════════════════════════════════
    // 6) حركة المنتجات
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<ProductMovementReportDto>>> GetMovementsAsync(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null,
        CancellationToken ct = default)
    {
        // F-14 (Minor #5): نفس رفض DirectReportService — التصفية حسب المستودع غير مدعومة في العقد الحقيقي
        if (warehouseId.HasValue)
            return Task.FromResult(Result<IReadOnlyList<ProductMovementReportDto>>.Failure(
                "تصفية تقرير حركة المنتج حسب المستودع غير مدعومة حالياً"));

        // F-15 (Minor #4): نفس رفض ReportService.GetProductMovementsReportAsync — null = كل الأصناف والقيمة <= 0 مرفوضة
        if (productId.HasValue && productId.Value <= 0)
            return Task.FromResult(Result<IReadOnlyList<ProductMovementReportDto>>.Failure("معرف المنتج غير صالح"));

        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<ProductMovementReportDto>>.Failure(DateRangeError));

        try
        {
            var rows = ApplyRunningBalances(BuildMovements())
                .Where(x => !productId.HasValue || x.Movement.ProductId == productId.Value)
                .Where(x => !from.HasValue || x.Movement.Date >= from.Value.Date)
                .Where(x => !to.HasValue || x.Movement.Date <= to.Value.Date)
                // G7-R1b (RULE-N167): نظير ReportRepository.GetProductMovementsReportAsync:661-664 —
                // العرض تنازلي بالتاريخ، والتعادل يبقى على ترتيب السلسلة الأصلي تصاعدياً (OrderByDescending مستقر):
                // CreatedAt ← TransactionId ← LineId (لا بنص ReferenceNo العربي)
                .OrderByDescending(x => x.Movement.Date)
                .ThenBy(x => x.Movement.TransactionId)
                .ThenBy(x => x.Movement.LineId)
                .Select(x => new ProductMovementReportDto(
                    Date: x.Movement.Date,
                    WarehouseName: x.Movement.WarehouseName,
                    MovementType: x.Movement.MovementType,
                    ReferenceNo: x.Movement.ReferenceNo,
                    QuantityChange: Qty(x.Movement.QuantityChange),
                    QuantityAfter: Qty(x.QuantityAfter),
                    ProductId: x.Movement.ProductId,
                    ReferenceId: x.Movement.ReferenceId ?? 0))
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<ProductMovementReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<ProductMovementReportDto>>.Failure(MovementsError));
        }
    }

    // ═══════════════════════════════════════════════
    // 7) المخزون المنخفض
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<LowStockReportDto>>> GetLowStockAsync(
        int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            var rows = BuildLowStockStockRows()
                .Where(r => !warehouseId.HasValue || r.WarehouseId == warehouseId.Value)
                .OrderBy(r => r.ProductName)
                .Select(r =>
                {
                    var reorder = ReorderLevelOf(r.ProductId);
                    var deficit = Money(reorder - r.Quantity);
                    var units = UnitsOf(r.ProductId);

                    var boxes = 0m;
                    var remainder = deficit;
                    if (units.Factor > 1m)
                    {
                        boxes = Math.Floor(deficit / units.Factor);
                        remainder = Money(deficit - boxes * units.Factor);
                    }

                    return new LowStockReportDto(
                        ProductId: r.ProductId,
                        ProductName: r.ProductName,
                        CategoryName: r.CategoryName,
                        WarehouseName: r.WarehouseName,
                        CurrentRetailQty: Qty(r.Quantity),
                        ReorderLevelRetailQty: Qty(reorder),
                        DeficitRetailQty: Qty(deficit),
                        SuggestedWholesaleBoxes: Qty(boxes),
                        SuggestedRetailRemainder: Qty(remainder),
                        WholesaleUnitName: units.Wholesale,
                        RetailUnitName: units.Retail,
                        ConversionFactor: Qty(units.Factor));
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<LowStockReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<LowStockReportDto>>.Failure(LowStockError));
        }
    }

    // ═══════════════════════════════════════════════
    // 8) المنتجات منتهية الصلاحية
    // ═══════════════════════════════════════════════
    /// <summary>
    /// G7-F3 (قرار المالك 2026-12-28 — «سطر لكل دفعة منتهية بمستودعها») — نظير
    /// <c>ReportService.GetExpiredProductsReportAsync</c>: سطر لكل <b>دفعة</b> منتهية (QuantityRemaining &gt; 0)
    /// بمستودعها: <c>WarehouseName</c> حقيقي (لا null) · <c>CurrentStock</c> = QuantityRemaining للدفعة ·
    /// <c>DaysExpired</c> بإشارة دلالية (موجب منتهي · 0 اليوم · سالب ينتهي خلال |N| يوماً) ·
    /// و<c>WarehouseId</c> (<c>short</c>) و<c>BatchId</c> (<c>int</c>) من الدفعة نفسها (RULE-N254).
    /// </summary>
    public Task<Result<IReadOnlyList<ExpiredProductDto>>> GetExpiredProductsAsync(
        int thresholdDays = 0, CancellationToken ct = default)
    {
        // تكافؤ الرفض (RULE-N167): نفس رفض طبقة الأعمال — لا كتم للقيمة السالبة بـ Math.Max
        if (thresholdDays < 0)
            return Task.FromResult(Result<IReadOnlyList<ExpiredProductDto>>.Failure(ThresholdDaysError));

        try
        {
            var today = DateTime.Today;
            var limit = today.AddDays(thresholdDays);

            var rows = MockInventoryData.Batches
                .Where(b => b.ExpiryDate.HasValue)
                // F-33: الدفعات المستهلكة (QuantityRemaining = 0) لا تُعدّ منتهية الصلاحية
                .Where(b => b.QuantityRemaining > 0m)
                .Where(b => b.ExpiryDate!.Value.ToDateTime(TimeOnly.MinValue).Date <= limit)
                .OrderBy(b => b.ExpiryDate)
                .ThenBy(b => b.Id)
                .Select(b =>
                {
                    var expiry = b.ExpiryDate!.Value.ToDateTime(TimeOnly.MinValue).Date;
                    var warehouseName = MockData.Warehouses.FirstOrDefault(w => w.Id == b.WarehouseId)?.Name;
                    return new ExpiredProductDto(
                        ProductId: b.ProductId,
                        ProductName: ProductNameOf(b.ProductId, b.ProductName),
                        CategoryName: CategoryNameOf(b.ProductId),
                        WarehouseName: string.IsNullOrWhiteSpace(warehouseName) ? "غير معروف" : warehouseName,
                        CurrentStock: Qty(b.QuantityRemaining),
                        ExpirationDate: expiry,
                        DaysExpired: (today - expiry).Days,
                        WarehouseId: b.WarehouseId,
                        BatchId: b.Id);
                })
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<ExpiredProductDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<ExpiredProductDto>>.Failure(ExpiredError));
        }
    }

    // ═══════════════════════════════════════════════
    // 9) أرصدة المخزون
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<StockBalanceReportDto>>> GetStockBalanceAsync(
        int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            var rows = BuildStockRows()
                .Where(r => !warehouseId.HasValue || r.WarehouseId == warehouseId.Value)
                .OrderBy(r => r.WarehouseName)
                .ThenBy(r => r.ProductName)
                .Select(r => new StockBalanceReportDto(
                    ProductId: r.ProductId,
                    ProductName: r.ProductName,
                    CategoryName: r.CategoryName,
                    WarehouseId: r.WarehouseId,
                    WarehouseName: r.WarehouseName,
                    CurrentStock: Qty(r.Quantity),
                    ReorderLevel: Qty(ReorderLevelOf(r.ProductId)),
                    Cost: Money(r.UnitCost),
                    TotalValue: r.TotalValue))
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<StockBalanceReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<StockBalanceReportDto>>.Failure(StockBalanceError));
        }
    }

    // ═══════════════════════════════════════════════
    // 10) حركة المستودعات
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<WarehouseMovementReportDto>>> GetWarehouseMovementsAsync(
        int? warehouseId = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure(DateRangeError));

        try
        {
            var rows = ApplyRunningBalances(BuildMovements())
                .Where(x => !warehouseId.HasValue || x.Movement.WarehouseId == warehouseId.Value)
                .Where(x => !from.HasValue || x.Movement.Date >= from.Value.Date)
                .Where(x => !to.HasValue || x.Movement.Date <= to.Value.Date)
                .OrderByDescending(x => x.Movement.Date)
                .ThenBy(x => x.Movement.ProductName)
                .Select(x => new WarehouseMovementReportDto(
                    Date: x.Movement.Date,
                    ProductId: x.Movement.ProductId,
                    ProductName: x.Movement.ProductName,
                    WarehouseName: x.Movement.WarehouseName,
                    MovementType: x.Movement.MovementType,
                    QuantityChange: Qty(x.Movement.QuantityChange),
                    QuantityBefore: Qty(x.QuantityBefore),
                    QuantityAfter: Qty(x.QuantityAfter),
                    ReferenceType: x.Movement.ReferenceType,
                    ReferenceId: x.Movement.ReferenceId))
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<WarehouseMovementReportDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure(WarehouseMovementsError));
        }
    }

    // ═══════════════════════════════════════════════
    // 11) دفتر حركة المخزون التفصيلي
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<DetailedStockLedgerDto>>> GetDetailedStockLedgerAsync(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null,
        CancellationToken ct = default)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure(DateRangeError));

        try
        {
            var rows = ApplyRunningBalances(BuildMovements())
                .Where(x => !productId.HasValue || x.Movement.ProductId == productId.Value)
                .Where(x => !warehouseId.HasValue || x.Movement.WarehouseId == warehouseId.Value)
                .Where(x => !from.HasValue || x.Movement.Date >= from.Value.Date)
                .Where(x => !to.HasValue || x.Movement.Date <= to.Value.Date)
                .OrderBy(x => x.Movement.Date)
                // G7-R1 (RULE-N167): نظير ReportRepository.GetDetailedStockLedgerAsync:855-857 — التعادل بالترتيب
                // CreatedAt ← TransactionId ← LineId (لا بنص ReferenceNo العربي الذي تغيّرت دلالته)
                .ThenBy(x => x.Movement.TransactionId)
                .ThenBy(x => x.Movement.LineId)
                .Select(x => new DetailedStockLedgerDto(
                    Date: x.Movement.Date,
                    // G7-F3 — نظير ReportRepository.GetDetailedStockLedgerAsync:910: رقم الحركة هو ReferenceNo
                    ReferenceNo: x.Movement.TransactionNo,
                    // G7-F3 — نظير ReportRepository.GetDetailedStockLedgerAsync:912-913: نص عربي مع السقوط لنوع الحركة العربي
                    ReferenceType: x.Movement.ReferenceType ?? x.Movement.MovementType,
                    MovementType: x.Movement.MovementType,
                    QuantityBefore: Qty(x.QuantityBefore),
                    QuantityChange: Qty(x.Movement.QuantityChange),
                    QuantityAfter: Qty(x.QuantityAfter),
                    UnitCost: Money(x.Movement.UnitCost),
                    TotalCost: x.Movement.TotalCost,
                    CreatedBy: x.Movement.CreatedBy,
                    ProductId: x.Movement.ProductId,
                    ReferenceId: x.Movement.ReferenceId ?? 0,
                    // G7-F3 / E-M5 — اسم الصنف (Hidden/عمود «اسم الصنف» في الشاشة)
                    ProductName: x.Movement.ProductName))
                .ToList();

            return Task.FromResult(Result<IReadOnlyList<DetailedStockLedgerDto>>.Success(rows));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure(DetailedLedgerError));
        }
    }

    // ═══════════════════════════════════════════════
    // 12) تقرير المرتجعات
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<ReturnsReportDto>>> GetReturnsReportAsync(
        string? returnType = null, DateTime? from = null, DateTime? to = null, int? productId = null,
        CancellationToken ct = default)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            return Task.FromResult(Result<IReadOnlyList<ReturnsReportDto>>.Failure(DateRangeError));

        try
        {
            var rows = new List<ReturnsReportDto>();

            if (string.IsNullOrWhiteSpace(returnType)
                || returnType.Equals("Sales", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var salesReturn in MockReturnsData.SalesReturns
                             .Where(r => r.Status == Posted)
                             .Where(r => !from.HasValue || r.ReturnDate.Date >= from.Value.Date)
                             .Where(r => !to.HasValue || r.ReturnDate.Date <= to.Value.Date))
                {
                    foreach (var item in salesReturn.Items
                                 .Where(i => !productId.HasValue || i.ProductId == productId.Value))
                    {
                        rows.Add(new ReturnsReportDto(
                            ReturnNo: salesReturn.ReturnNo.ToString(),
                            Date: salesReturn.ReturnDate.Date,
                            Type: SalesReturnType,
                            PartyName: salesReturn.CustomerName,
                            ProductName: item.ProductName,
                            Quantity: Qty(item.Quantity * BaseFactorOf(item.ProductUnitId)),
                            Amount: Money(item.LineTotal),
                            Reason: salesReturn.ReturnReason ?? salesReturn.Notes,
                            Status: PostedLabel(salesReturn.Status),
                            ReturnId: salesReturn.Id,
                            PartyId: salesReturn.CustomerId,
                            ProductId: item.ProductId));
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(returnType)
                || returnType.Equals("Purchases", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var purchaseReturn in MockReturnsData.PurchaseReturns
                             .Where(r => r.Status == Posted)
                             .Where(r => !from.HasValue || r.ReturnDate.ToDateTime(TimeOnly.MinValue).Date >= from.Value.Date)
                             .Where(r => !to.HasValue || r.ReturnDate.ToDateTime(TimeOnly.MinValue).Date <= to.Value.Date))
                {
                    var date = purchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue).Date;

                    foreach (var item in purchaseReturn.Items
                                 .Where(i => !productId.HasValue || i.ProductId == productId.Value))
                    {
                        rows.Add(new ReturnsReportDto(
                            ReturnNo: purchaseReturn.ReturnNo.ToString(),
                            Date: date,
                            Type: PurchaseReturnType,
                            PartyName: purchaseReturn.SupplierName,
                            ProductName: item.ProductName,
                            Quantity: Qty(item.Quantity * BaseFactorOf(item.ProductUnitId)),
                            Amount: Money(item.LineTotal),
                            Reason: purchaseReturn.Notes,
                            Status: PostedLabel(purchaseReturn.Status),
                            ReturnId: purchaseReturn.Id,
                            PartyId: purchaseReturn.SupplierId,
                            ProductId: item.ProductId));
                    }
                }
            }

            return Task.FromResult(Result<IReadOnlyList<ReturnsReportDto>>.Success(
                rows.OrderByDescending(r => r.Date).ToList()));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<ReturnsReportDto>>.Failure(ReturnsError));
        }
    }

    // ═══════════════════════════════════════════════
    // 13) تقرير الأعمار
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<AgingReportDto>>> GetAgingReportAsync(
        string partyType = "Customers", int? partyId = null, CancellationToken ct = default)
    {
        try
        {
            // G8-F2: نفس حارس ReportService.GetAgingReportAsync:238-244 — رفض عربي صريح للنوع غير المعروف (بلا فارغ/عربي)
            var isCustomers = string.Equals(partyType, "Customers", StringComparison.OrdinalIgnoreCase);
            var isSuppliers = string.Equals(partyType, "Suppliers", StringComparison.OrdinalIgnoreCase);

            if (!isCustomers && !isSuppliers)
                return Task.FromResult(Result<IReadOnlyList<AgingReportDto>>.Failure(UnknownPartyTypeError));

            var today = DateTime.Today;
            var rows = new List<AgingReportDto>();

            if (isCustomers)
            {
                // S-2 (Major #2 / D-07-4): نفس قاعدة PartyBalanceCalculator.BuildAgingReportAsync —
                // الفواتير المرحّلة فقط، والائتمانات (مرتجعات net + سندات قبض) توزَّع FIFO من الأقدم.
                var postedInvoices = MockData.Invoices.Where(i => i.Status == Posted).ToList();
                var postedReturns = MockReturnsData.SalesReturns.Where(r => r.Status == Posted).ToList();
                var postedReceipts = MockCustomerReceiptsData.Receipts.Where(r => r.Status == Posted).ToList();

                // G8-F2: كل العملاء بلا فلتر IsActive — الطرف المعطَّل له مستندات قديمة فيظهر في التقادم (نفس PartyBalanceCalculator:133)
                foreach (var customer in MockData.Customers
                             .Where(c => !partyId.HasValue || c.Id == partyId.Value))
                {
                    var openInvoices = postedInvoices
                        .Where(i => i.CustomerId == customer.Id)
                        .OrderBy(i => i.InvoiceDate)
                        .ThenBy(i => i.Id)
                        .Select(i => (Date: i.InvoiceDate.Date, Open: i.NetTotal - i.PaidAmount))
                        .ToList();

                    // TASK-088: عكس سند القبض المرحّل (T3) يُنقص ائتمان العميل ⇒ يزيد المستحق عليه.
                    var credits = postedReturns.Where(r => r.CustomerId == customer.Id)
                                      .Sum(MockCashBoxReportDesktopService.SalesReturnNetAmount)
                                  + postedReceipts.Where(r => r.CustomerId == customer.Id).Sum(r => r.Amount)
                                  - MockCashBoxReportDesktopService.PostedCustomerReceiptReversals(customer.Id);

                    rows.Add(BuildAgingRow(customer.Id, customer.Name, openInvoices, credits, today));
                }
            }
            else if (isSuppliers)
            {
                // R-1 (TASK-066): SupplierPaymentDto يحمل Status — تُحتسب السندات المرحّلة فقط (نفس شرط BLL: Status == Posted)
                var postedInvoices = MockPurchasesData.Purchases.Where(p => p.Status == Posted).ToList();
                var postedReturns = MockReturnsData.PurchaseReturns.Where(r => r.Status == Posted).ToList();
                var payments = MockSupplierPaymentsData.Payments.Where(p => p.Status == Posted).ToList();

                // G8-F2: كل الموردين بلا فلتر IsActive — الطرف المعطَّل له مستندات قديمة فيظهر في التقادم (نفس PartyBalanceCalculator:172)
                foreach (var supplier in MockSuppliersData.Suppliers
                             .Where(s => !partyId.HasValue || s.Id == partyId.Value))
                {
                    var openInvoices = postedInvoices
                        .Where(p => p.SupplierId == supplier.Id)
                        .OrderBy(p => p.InvoiceDate)
                        .ThenBy(p => p.Id)
                        .Select(p => (Date: p.InvoiceDate.ToDateTime(TimeOnly.MinValue), Open: p.NetTotal - p.PaidAmount))
                        .ToList();

                    // TASK-088: عكس سند الصرف المرحّل (T4) يُنقص ائتمان المورد ⇒ يزيد المستحق له.
                    var credits = postedReturns.Where(r => r.SupplierId == supplier.Id)
                                      .Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount)
                                  + payments.Where(p => p.SupplierId == supplier.Id).Sum(p => p.Amount)
                                  - MockCashBoxReportDesktopService.PostedSupplierPaymentReversals(supplier.Id);

                    rows.Add(BuildAgingRow(supplier.Id, supplier.Name, openInvoices, credits, today));
                }
            }

            return Task.FromResult(Result<IReadOnlyList<AgingReportDto>>.Success(
                rows.OrderByDescending(r => r.TotalDue).ToList()));
        }
        catch
        {
            return Task.FromResult(Result<IReadOnlyList<AgingReportDto>>.Failure(AgingError));
        }
    }

    // ═══════════════════════════════════════════════
    // مخازن البيانات المساعدة — الأصناف والمخزون
    // ═══════════════════════════════════════════════

    private sealed record StockRow(
        int ProductId,
        string ProductName,
        string CategoryName,
        string UnitName,
        int WarehouseId,
        string WarehouseName,
        decimal Quantity,
        decimal UnitCost,
        decimal TotalValue);

    /// <summary>حركة مخزنية واحدة مشتقة من مستند مرحّل.</summary>
    private sealed record StockMovement(
        DateTime Date,
        int ProductId,
        string ProductName,
        int WarehouseId,
        string WarehouseName,
        string MovementType,
        int TransactionId,
        int LineId,
        string TransactionNo,
        string ReferenceNo,
        string? ReferenceType,
        int? ReferenceId,
        decimal QuantityChange,
        decimal UnitCost,
        decimal TotalCost,
        string? CreatedBy);

    private sealed record MovementBalance(
        StockMovement Movement,
        decimal QuantityBefore,
        decimal QuantityAfter);

    /// <summary>
    /// الأرصدة لكل صنف/مخزن: من دفعات المخزون عند وجودها (كمية = مجموع المتبقي وتكلفة = متوسط مرجّح)،
    /// وإلا من رصيد الصنف الحالي في المخزن الرئيسي بتكلفة وحدة الصنف الأساسية (<c>CostPrice</c>) —
    /// نفس F-07 في BLL بعد سقوط جدول <c>ProductPrices</c> (TASK-021) فلا سعر مرجعي ثانٍ يُقرأ.
    /// ملاحظة (G9-F4 — تصحيح توثيق): بذور <c>MockData.CreateInvoice</c> تكتب <c>UnitCost</c> من
    /// <c>ProductUnits.CostPrice</c> (R-14)؛ وتقارير التكلفة تقرأ <c>UnitCost</c> إن كان &gt; 0
    /// وإلا تسقط إلى <c>ProductUnits.CostPrice</c> للوحدة (احتياط) — البيت الواحد <c>MockInvoiceMath.LineCost</c>.
    /// </summary>
    private static List<StockRow> BuildStockRows()
    {
        var rows = new List<StockRow>();

        foreach (var product in MockData.Products)
        {
            var batches = MockInventoryData.Batches
                .Where(b => b.ProductId == product.Id)
                .ToList();

            if (batches.Count > 0)
            {
                foreach (var group in batches.GroupBy(b => b.WarehouseId))
                {
                    var quantity = group.Sum(b => b.QuantityRemaining);
                    var value = group.Sum(b => b.QuantityRemaining * b.UnitCost);

                    rows.Add(new StockRow(
                        product.Id,
                        product.Name,
                        CategoryNameOf(product.Id),
                        BaseUnitNameOf(product.Id),
                        group.Key,
                        WarehouseNameOf(group.Key),
                        Qty(quantity),
                        Money(quantity > 0m ? value / quantity : group.Max(b => b.UnitCost)),
                        Money(value)));
                }
            }
            else
            {
                rows.Add(new StockRow(
                    product.Id,
                    product.Name,
                    CategoryNameOf(product.Id),
                    BaseUnitNameOf(product.Id),
                    1,
                    WarehouseNameOf(1),
                    Qty(product.CurrentStock),
                    Money(BaseUnitCostOf(product.Id)),
                    Money(Qty(product.CurrentStock) * Money(BaseUnitCostOf(product.Id)))));
            }
        }

        return rows;
    }

    /// <summary>
    /// حركات المخزون من <b>سجل الحركات الواحد</b> <see cref="MockInventoryData.Movements"/> (RULE-N169) —
    /// لا تُشتق من الفواتير هنا بعد اليوم: بيت الحركات واحد، فما يراه المالك في شاشة حركات المخزون
    /// هو نفسه ما يُقرأ في التقارير (وعاء واحد لا نسختان تتباعدان).
    /// <para>
    /// الإشارة تُقرأ بـ <see cref="MockStockLedger.SignedChangeOf"/> (نفس قاعدة الكتابة في السجل):
    /// الجرد/التسوية يحفظان إشارتهما، وبقية الأنواع تُستنتج إشارتها من نوع الحركة.
    /// </para>
    /// </summary>
    private static List<StockMovement> BuildMovements()
    {
        var movements = new List<StockMovement>();

        foreach (var transaction in MockInventoryData.Movements)
        {
            var type = (InventoryTxType)transaction.MovementType;

            foreach (var line in transaction.Lines)
            {
                // الحركة تحمل وحدة الصنف لا الصنف نفسه — والصنف يُقرأ من وحدة السطر
                var unit = MockData.ProductUnits.FirstOrDefault(u => u.Id == line.ProductUnitId);
                if (unit is null)
                    continue;

                // RULE-N207 — الكمية تُحوَّل إلى وحدة الأساس بمعامل وحدتها (وإشارة التسوية/الجرد تبقى كما هي)،
                // وتكلفة الوحدة المخزّنة في الحركة تصير تكلفة وحدة أساس = UnitCost ÷ Factor (مطابق للباك-إند)
                var factor = BaseFactorOf(line.ProductUnitId);
                var baseQuantity = line.Quantity * factor;

                var movementTypeName = MovementTypeNameOf(type);
                var referenceTypeName = ReferenceTypeNameOf(transaction.ReferenceType);

                movements.Add(new StockMovement(
                    Date: transaction.CreatedAt.Date,
                    ProductId: unit.ProductId,
                    ProductName: ProductNameOf(unit.ProductId, line.ProductUnitName),
                    WarehouseId: transaction.WarehouseId,
                    WarehouseName: transaction.WarehouseName ?? WarehouseNameOf(transaction.WarehouseId),
                    MovementType: movementTypeName,
                    TransactionId: transaction.Id,
                    LineId: line.Id,
                    TransactionNo: transaction.TransactionNo,
                    // G7-F3 — نظير ReportRepository.GetProductMovementsReportAsync:653: «<النص العربي> #<ReferenceId>»
                    ReferenceNo: $"{referenceTypeName ?? movementTypeName} #{transaction.ReferenceId?.ToString(CultureInfo.InvariantCulture)}",
                    ReferenceType: referenceTypeName,
                    ReferenceId: transaction.ReferenceId,
                    QuantityChange: MockStockLedger.SignedChangeOf(baseQuantity, type),
                    UnitCost: Money(line.UnitCost / factor),
                    TotalCost: Money(Math.Abs(line.Quantity) * line.UnitCost),
                    CreatedBy: UserNameOf(transaction.CreatedByUserName)));
            }
        }

        // G7-R1: نفس ترتيب BLL — CreatedAt ← TransactionId ← LineId (ترتيب حساب الرصيد الجاري)
        return movements
            .OrderBy(m => m.Date)
            .ThenBy(m => m.TransactionId)
            .ThenBy(m => m.LineId)
            .ToList();
    }

    /// <summary>اسم نوع الحركة العربي المعروض في عمود «نوع الحركة» — لكل نوع في <see cref="InventoryTxType"/> نص واحد.</summary>
    private static string MovementTypeNameOf(InventoryTxType type) => type switch
    {
        InventoryTxType.Purchase => PurchaseMovement,
        InventoryTxType.PurchaseReturn => PurchaseReturnMovement,
        InventoryTxType.Sale => SalesMovement,
        InventoryTxType.SaleReturn => SalesReturnMovement,
        InventoryTxType.TransferOut => TransferOutMovement,
        InventoryTxType.TransferIn => TransferInMovement,
        InventoryTxType.Count => CountMovement,
        InventoryTxType.Damage => DamageMovement,
        InventoryTxType.OpeningBalance => OpeningBalanceMovement,
        InventoryTxType.InternalIssue => InternalIssueMovement,
        InventoryTxType.InternalReceipt => InternalReceiptMovement,
        _ => AdjustmentMovement
    };

    /// <summary>
    /// G7-F3 (RULE-N28) — النص العربي لنوع المستند المرجعي المحفوظ في الحركة، حرفياً كـ
    /// <c>ReportRepository.GetInventoryReferenceTypeArabic</c>:1432-1443 (كانت إنجليزية).
    /// </summary>
    private static string? ReferenceTypeNameOf(byte? referenceType) => referenceType switch
    {
        (byte)RefType.PurchaseInvoice => "فاتورة شراء",
        (byte)RefType.SalesInvoice => "فاتورة بيع",
        (byte)RefType.PurchaseReturn => "مرتجع شراء",
        (byte)RefType.SalesReturn => "مرتجع بيع",
        (byte)RefType.Transfer => "تحويل",
        (byte)RefType.Count => "جرد",
        (byte)RefType.Adjustment => "تسوية",
        _ => null
    };

    /// <summary>الرصيد قبل/بعد لكل حركة، محسوباً لكل (صنف، مخزن) على كل الحركات قبل الفلترة.</summary>
    private static List<MovementBalance> ApplyRunningBalances(List<StockMovement> movements)
    {
        var balances = new Dictionary<(int ProductId, int WarehouseId), decimal>();
        var result = new List<MovementBalance>(movements.Count);

        foreach (var movement in movements)
        {
            var key = (movement.ProductId, movement.WarehouseId);
            var before = balances.GetValueOrDefault(key, 0m);
            var after = Qty(before + movement.QuantityChange);
            balances[key] = after;

            result.Add(new MovementBalance(movement, Qty(before), after));
        }

        return result;
    }

    /// <summary>
    /// صف تقادم واحد — نظير PartyBalanceCalculator.BuildAgingReportAsync (S-2 / Major #2 — D-07-4):
    /// الائتمانات (سندات/مرتجعات/دفعات) توزَّع FIFO على الفواتير المرحّلة من الأقدم (InvoiceDate ثم Id)،
    /// وشريحة أقدم رصيد قائم بعد التوزيع تحدد عمره، وفائض الائتمان السالب يُسجَّل في «حالي»،
    /// ومجموع الشرائح الخمس = الرصيد الموحّد = <c>TotalBalance</c> = <c>TotalDue</c>.
    /// </summary>
    private static AgingReportDto BuildAgingRow(
        int partyId,
        string name,
        List<(DateTime Date, decimal Open)> openInvoicesOldestFirst,
        decimal creditsTotal,
        DateTime today)
    {
        var (buckets, _) = ComputeAgingBuckets(openInvoicesOldestFirst, creditsTotal, today);
        var totalBalance = Money(buckets.Sum());

        return new AgingReportDto(
            name,
            totalBalance,
            buckets[0],
            buckets[1],
            buckets[2],
            buckets[3],
            buckets[4],
            totalBalance,
            partyId);
    }

    /// <summary>
    /// قاعدة التقادم الموحّدة — نظير PartyBalanceCalculator.ComputeAgingBuckets (RULE-N169/N172):
    /// توزيع FIFO للائتمانات على الفواتير من الأقدم أولاً، ثم تجميع المتبقي في الشرائح عبر
    /// <see cref="AgingBucketIndex"/>، وإعادة فهرس أقدم رصيد قائم (يستهلكه AgingBucket إن وُجد).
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

            var due = Money(invoice.Open - applied);
            if (due <= 0m)
                continue;

            var bucketIndex = AgingBucketIndex((today - invoice.Date.Date).Days);
            oldestBucketIndex ??= bucketIndex;
            buckets[bucketIndex] += due;
        }

        // تجاوز السندات/المرتجعات/الدفعات لرصيد الفواتير (دفع زائد) ⇒ الفارق السالب في «حالي»
        // حتى يبقى مجموع الشرائح مساوياً للرصيد الحقيقي الموحّد.
        if (remainingCredits > 0m)
            buckets[0] -= Money(remainingCredits);

        for (var i = 0; i < buckets.Length; i++)
            buckets[i] = Money(buckets[i]);

        return (buckets, oldestBucketIndex);
    }

    /// <summary>فهرس شريحة التقادم: 0=حالي · 1=1-30 · 2=31-60 · 3=61-90 · 4=أكثر من 90 — نفس حدود PartyBalanceCalculator.AgingBucketIndex.</summary>
    private static int AgingBucketIndex(int ageDays) => ageDays switch
    {
        <= 0 => 0,
        <= 30 => 1,
        <= 60 => 2,
        <= 90 => 3,
        _ => 4
    };

    /// <summary>
    /// صفوف المخزون المنخفض (الرصيد ≤ حد الطلب والحد > 0) — بيت واحد يستهلكه تقرير المخزون المنخفض
    /// وعدّاد لوحة التحكم (<see cref="MockDashboardDesktopService"/>) فلا تتباعد نسختان (RULE-N169/N172).
    /// </summary>
    private static List<StockRow> BuildLowStockStockRows()
        => BuildStockRows()
            .Where(r => ReorderLevelOf(r.ProductId) > 0m && r.Quantity <= ReorderLevelOf(r.ProductId))
            .ToList();

    /// <summary>عدد أصناف المخزون المنخفض — نفس صفوف تقرير المخزون المنخفض (يستهلكه لوحة التحكم).</summary>
    internal static int CountLowStockItems() => BuildLowStockStockRows().Count;

    // ═══════════════════════════════════════════════
    // مخازن البيانات المساعدة — الأصناف والوحدات والمستخدمون
    // ═══════════════════════════════════════════════

    private static string ProductNameOf(int productId, string? fallback)
    {
        var product = MockData.Products.FirstOrDefault(p => p.Id == productId);
        if (product is not null)
            return product.Name;

        return string.IsNullOrWhiteSpace(fallback) ? $"صنف {productId}" : fallback!;
    }

    private static string CategoryNameOf(int productId)
    {
        var product = MockData.Products.FirstOrDefault(p => p.Id == productId);
        if (product is null || string.IsNullOrWhiteSpace(product.CategoryName))
            return Uncategorized;

        return product.CategoryName!;
    }

    private static decimal ReorderLevelOf(int productId)
        => MockData.Products.FirstOrDefault(p => p.Id == productId)?.ReorderLevel ?? 0m;

    private static string WarehouseNameOf(int warehouseId)
    {
        var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == warehouseId);
        return string.IsNullOrWhiteSpace(warehouse?.Name) ? DefaultWarehouseName : warehouse!.Name;
    }

    private static string BaseUnitNameOf(int productId)
        => MockData.ProductUnits.FirstOrDefault(u => u.ProductId == productId && u.IsBaseUnit)?.UnitName
           ?? DefaultUnitName;

    private static decimal BaseUnitCostOf(int productId)
        => MockData.ProductUnits.FirstOrDefault(u => u.ProductId == productId && u.IsBaseUnit)?.CostPrice ?? 0m;

    /// <summary>
    /// معامل وحدة السطر إلى وحدة الأساس (<c>RULE-N207</c>): يُقرأ من <c>ProductUnits.ConversionFactor</c>
    /// بمعرّف وحدة السطر؛ الوحدة غير الموجودة أو المعامل غير الموجب يُعامَلان <c>1</c> فلا تتغيّر الكمية.
    /// </summary>
    private static decimal BaseFactorOf(int productUnitId)
    {
        var factor = MockData.ProductUnits.FirstOrDefault(u => u.Id == productUnitId)?.ConversionFactor ?? 1m;
        return factor > 0m ? factor : 1m;
    }

    /// <summary>
    /// وحدة التفكيك الهرمي للنقص (RULE-N208): أكبر وحدة مشتقة (Factor &gt; 1) — نفس ترتيب
    /// ReportRepository.GetLowStockReportAsync (<c>OrderByDescending(u =&gt; u.Factor)</c>) — والباقي بالوحدة الأساسية.
    /// </summary>
    private static (string Retail, string Wholesale, decimal Factor) UnitsOf(int productId)
    {
        var units = MockData.ProductUnits.Where(u => u.ProductId == productId).ToList();
        var baseUnit = units.FirstOrDefault(u => u.IsBaseUnit) ?? units.FirstOrDefault();
        var wholesale = units
            .Where(u => !u.IsBaseUnit && u.ConversionFactor > 1m)
            .OrderByDescending(u => u.ConversionFactor)
            .FirstOrDefault();

        return (baseUnit?.UnitName ?? DefaultUnitName,
                wholesale?.UnitName ?? NoValue,
                wholesale?.ConversionFactor ?? 1m);
    }

    private static decimal Qty(decimal value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);

    /// <summary>اسم منشئ الحركة المحفوظ في الحركة نفسها — وإلا «النظام».</summary>
    private static string? UserNameOf(string? createdByUserName)
    {
        return string.IsNullOrWhiteSpace(createdByUserName) ? SystemUser : createdByUserName;
    }

    private static string PostedLabel(int status) => status == Posted ? "مرحل" : status == 1 ? "مسودة" : "ملغي";

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
