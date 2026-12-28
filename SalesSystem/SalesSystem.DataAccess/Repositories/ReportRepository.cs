using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.DTO;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Helpers;
using SalesSystem.DataAccess;

namespace SalesSystem.DataAccess.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly SalesDbContext _context;
    private readonly ILogger<ReportRepository> _logger;

    public ReportRepository(SalesDbContext context, ILogger<ReportRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<SalesReportDto>> GetSalesReportAsync(int? warehouseId, DateTime from, DateTime to, CancellationToken ct)
    {
        var startDate = from.Date;
        // F-15/F-16: حد أعلى آمن عند DateTime.MaxValue — يشمل اليوم الأخير كاملاً (>= from و < بداية اليوم التالي)
        var endExclusive = EndOfDayExclusive(to);

        // TASK-086 §16: المخزَّن في SalesInvoices.PaidAmount/RemainingAmount هو المدفوع عند إنشاء الفاتورة فقط ولا يُعدَّل
        // عند سندات القبض — فالقيم الفعلية = المخزَّن + تخصيصات سندات القبض المرحّلة (CustomerReceiptApplications)
        // − العكوس المُرحَّلة المرتبطة بالفاتورة (CashReversals · R-20-4 · TASK-084).
        // نفس دلالة CustomerReceiptApplicationCalculator.EffectivePaid/EffectiveRemaining في Business (لا يمكن لـDataAccess استدعاؤه)
        // ونظير GetPurchasesReportAsync في هذا المستودع (تخصيصات سندات الصرف المرحّلة وعكوسها).
        var invoices = await _context.SalesInvoices
            .Where(i => i.Status == InvoiceStatus.Posted &&
                        i.InvoiceDate >= startDate &&
                        i.InvoiceDate < endExclusive &&
                        (!warehouseId.HasValue || i.WarehouseId == warehouseId.Value))
            .OrderBy(i => i.InvoiceDate)
            .Select(i => new
            {
                i.Id,
                i.InvoiceNo,          // G6-M8: رقم الفاتورة الحقيقي (RULE-N254) — لا Id
                i.InvoiceDate,
                i.CustomerId,
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                i.PaidAmount
            })
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return new List<SalesReportDto>();

        var invoiceIds = invoices.Select(i => i.Id).ToList();

        // G6-F2 (M1): اسم العميل بـIgnoreQueryFilters — العميل المعطّل كان يسقط من Include فيظهر «عميل نقدي».
        // استعلام واحد لأسماء العملاء الموجودين في النتيجة فقط (نفس نمط GetPurchasesReportAsync:149-157).
        var customerIds = invoices.Select(i => i.CustomerId).Distinct().ToList();
        var customerNames = await _context.Customers
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(c => customerIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name })
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);

        var appliedAmounts = await _context.CustomerReceiptApplications
            .Where(a => invoiceIds.Contains(a.SalesInvoiceId) &&
                        a.CustomerReceipt != null &&
                        a.CustomerReceipt.Status == InvoiceStatus.Posted)
            .GroupBy(a => a.SalesInvoiceId)
            .Select(g => new
            {
                InvoiceId = g.Key,
                Amount = g.Sum(a => a.AppliedAmount)
            })
            .ToListAsync(ct);

        var postedAppliedByInvoice = appliedAmounts.ToDictionary(x => x.InvoiceId, x => x.Amount);

        // TASK-084 (R-20-4): العكوس المُرحَّلة المرتبطة بالفاتورة (اتجاه عكس سند قبض عميل) تُطرح من المخصص
        // المُرحَّل — المسودة/الملغاة لا تُطرح. نفس دلالة CustomerReceiptApplicationCalculator.GetPostedReversedByInvoiceAsync
        // وNetApplied (بحد أدنى صفر) وMockCustomerReceiptsData.EffectivePaid.
        var reversedAmounts = await _context.CashReversals
            .AsNoTracking()
            .Where(r => r.Direction == CashReversalDirection.CustomerReceiptReversal &&
                        r.Status == InvoiceStatus.Posted &&
                        r.OriginalInvoiceId.HasValue &&
                        invoiceIds.Contains(r.OriginalInvoiceId.Value))
            .GroupBy(r => r.OriginalInvoiceId!.Value)
            .Select(g => new
            {
                InvoiceId = g.Key,
                Amount = g.Sum(r => r.Amount)
            })
            .ToListAsync(ct);

        var postedReversedByInvoice = reversedAmounts.ToDictionary(x => x.InvoiceId, x => x.Amount);

        return invoices.Select(i =>
        {
            var postedApplied = postedAppliedByInvoice.GetValueOrDefault(i.Id, 0m);
            var postedReversed = postedReversedByInvoice.GetValueOrDefault(i.Id, 0m);
            // صافي المخصص = postedApplied − postedReversed بحد أدنى صفر (NetApplied) ⇒
            // effectivePaid = RoundMoney(PaidAmount المخزَّن + postedApplied − postedReversed) عند reversed ≤ applied
            var netApplied = Math.Max(0m, RoundMoney(postedApplied - postedReversed));
            var effectivePaid = RoundMoney(i.PaidAmount + netApplied);
            var effectiveRemaining = Math.Max(0m, RoundMoney(i.NetTotal - effectivePaid));

            var customerName = customerNames.TryGetValue(i.CustomerId, out var foundCustomerName)
                && !string.IsNullOrWhiteSpace(foundCustomerName)
                    ? foundCustomerName
                    : "غير معروف";

            return new SalesReportDto(
                i.InvoiceDate,
                i.Id,
                i.InvoiceNo,
                customerName,
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                effectivePaid,
                effectiveRemaining
            )
            {
                CustomerId = i.CustomerId
            };
        }).ToList();
    }

    public async Task<IEnumerable<PurchaseReportDto>> GetPurchasesReportAsync(int? warehouseId, DateTime from, DateTime to, CancellationToken ct)
    {
        var startDate = from.Date;
        // F-15/F-16: مقارنة DateOnly بالتاريخ وحده — شاملة لليوم الأخير وبلا AddDays تنفجر عند DateTime.MaxValue
        var fromDateOnly = DateOnly.FromDateTime(startDate);
        var toDateOnly = DateOnly.FromDateTime(to.Date);

        // TASK-081: المخزَّن في PurchaseInvoices.PaidAmount/RemainingAmount هو المدفوع عند إنشاء الفاتورة فقط ولا يُعدَّل
        // عند سندات الصرف — فالقيم الفعلية = المخزَّن + تخصيصات سندات الصرف المرحّلة (SupplierPaymentApplications)
        // − العكوس المُرحَّلة المرتبطة بالفاتورة (CashReversals · عكس سند صرف مورّد · R-20-4 · TASK-084).
        var invoices = await _context.PurchaseInvoices
            .Where(i => i.Status == InvoiceStatus.Posted &&
                        i.InvoiceDate >= fromDateOnly &&
                        i.InvoiceDate <= toDateOnly &&
                        (!warehouseId.HasValue || i.WarehouseId == warehouseId.Value))
            .OrderBy(i => i.InvoiceDate)
            .Select(i => new
            {
                i.Id,
                i.InvoiceNo,
                i.InvoiceDate,
                i.SupplierId,
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                i.PaidAmount
            })
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return new List<PurchaseReportDto>();

        var invoiceIds = invoices.Select(i => i.Id).ToList();

        // G5-R5b (M-1): اسم المورد بـIgnoreQueryFilters — المورد المعطّل كان يسقط من Include فيظهر «غير معروف».
        // استعلام واحد لأسماء الموردين الموجودين في النتيجة فقط (نفس نمط PurchaseReportService:115-121).
        var supplierIds = invoices.Select(i => i.SupplierId).Distinct().ToList();
        var supplierNames = await _context.Suppliers
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(s => supplierIds.Contains(s.Id))
            .Select(s => new { s.Id, s.Name })
            .ToDictionaryAsync(s => s.Id, s => s.Name, ct);

        var appliedAmounts = await _context.SupplierPaymentApplications
            .Where(a => invoiceIds.Contains(a.PurchaseInvoiceId) &&
                        a.SupplierPayment != null &&
                        a.SupplierPayment.Status == InvoiceStatus.Posted)
            .GroupBy(a => a.PurchaseInvoiceId)
            .Select(g => new
            {
                InvoiceId = g.Key,
                Amount = g.Sum(a => a.AppliedAmount)
            })
            .ToListAsync(ct);

        var postedAppliedByInvoice = appliedAmounts.ToDictionary(x => x.InvoiceId, x => x.Amount);

        // TASK-084 (R-20-4): العكوس المُرحَّلة المرتبطة بفاتورة الشراء (اتجاه عكس سند صرف مورّد) تُطرح من
        // المخصص المُرحَّل — المسودة/الملغاة لا تُطرح. نفس دلالة SupplierPaymentApplicationCalculator.GetPostedReversedByInvoiceAsync
        // وNetApplied (بحد أدنى صفر) وMockSupplierPaymentsData.EffectivePaid.
        var reversedAmounts = await _context.CashReversals
            .AsNoTracking()
            .Where(r => r.Direction == CashReversalDirection.SupplierPaymentReversal &&
                        r.Status == InvoiceStatus.Posted &&
                        r.OriginalInvoiceId.HasValue &&
                        invoiceIds.Contains(r.OriginalInvoiceId.Value))
            .GroupBy(r => r.OriginalInvoiceId!.Value)
            .Select(g => new
            {
                InvoiceId = g.Key,
                Amount = g.Sum(r => r.Amount)
            })
            .ToListAsync(ct);

        var postedReversedByInvoice = reversedAmounts.ToDictionary(x => x.InvoiceId, x => x.Amount);

        return invoices.Select(i =>
        {
            var postedApplied = postedAppliedByInvoice.GetValueOrDefault(i.Id, 0m);
            var postedReversed = postedReversedByInvoice.GetValueOrDefault(i.Id, 0m);
            // صافي المخصص = postedApplied − postedReversed بحد أدنى صفر (NetApplied) ⇒
            // effectivePaid = RoundMoney(PaidAmount المخزَّن + postedApplied − postedReversed) عند reversed ≤ applied
            var netApplied = Math.Max(0m, RoundMoney(postedApplied - postedReversed));
            var effectivePaid = RoundMoney(i.PaidAmount + netApplied);
            var effectiveRemaining = Math.Max(0m, RoundMoney(i.NetTotal - effectivePaid));

            var supplierName = supplierNames.TryGetValue(i.SupplierId, out var foundSupplierName)
                && !string.IsNullOrWhiteSpace(foundSupplierName)
                    ? foundSupplierName
                    : "غير معروف";

            return new PurchaseReportDto(
                i.InvoiceDate.ToDateTime(TimeOnly.MinValue),
                i.Id,
                i.InvoiceNo,
                supplierName,
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                effectivePaid,
                effectiveRemaining
            )
            {
                SupplierId = i.SupplierId
            };
        }).ToList();
    }

    public async Task<IEnumerable<StockReportDto>> GetStockReportAsync(int? warehouseId, CancellationToken ct)
    {
        // G7-F3 (RULE-N251): لا Include على ملاحة مفلترة (Product/Warehouse بفلتر IsActive) —
        // تُقرأ الصفوف ثم تُقرأ الأسماء/التصنيفات بمفاتيح المعرّفات عبر IgnoreQueryFilters (لا سقوط صامت لمعطّل).
        var query = _context.WarehouseStocks
            .AsNoTracking()
            .AsQueryable();

        if (warehouseId.HasValue)
        {
            query = query.Where(s => s.WarehouseId == warehouseId.Value);
        }

        var stocks = await query
            .Select(s => new { s.ProductId, s.WarehouseId, s.Quantity })
            .ToListAsync(ct);

        if (stocks.Count == 0)
            return new List<StockReportDto>();

        var productIds = stocks.Select(s => s.ProductId).Distinct().ToList();
        var warehouseIds = stocks.Select(s => s.WarehouseId).Distinct().ToList();

        var productsById = await GetProductLookupsAsync(productIds, ct);
        var categoryNames = await GetCategoryNamesAsync(
            productsById.Values.Select(p => p.CategoryId).Distinct().ToList(), ct);
        var warehouseNames = await GetWarehouseNamesAsync(warehouseIds, ct);

        var unitsByProduct = await GetProductUnitsAsync(productIds, ct);
        var batchValues = await GetWeightedBatchValuesAsync(productIds, ct);

        return stocks
            .Select(s =>
            {
                productsById.TryGetValue(s.ProductId, out var product);
                var baseUnit = FindBaseUnit(unitsByProduct, s.ProductId);
                var categoryName = product != null
                                   && categoryNames.TryGetValue(product.CategoryId, out var foundCategory)
                    ? foundCategory
                    : null;

                // F-07: التكلفة والقيمة من متوسط مرجّح لدفعات المخزون المتبقية (بالوحدة الأساسية)، وإلا سعر تكلفة الوحدة الأساسية
                decimal cost;
                decimal totalValue;
                if (batchValues.TryGetValue((s.ProductId, s.WarehouseId), out var batchValue))
                {
                    cost = batchValue.UnitCost;
                    totalValue = batchValue.TotalValue;
                }
                else
                {
                    cost = RoundMoney(baseUnit?.CostPrice ?? 0m);
                    totalValue = RoundMoney(s.Quantity * cost);
                }

                return new StockReportDto(
                    ProductId: s.ProductId,
                    ProductName: UnknownIfBlank(product?.Name),
                    CategoryName: UnknownIfBlank(categoryName, "غير مصنف"),
                    UnitName: string.IsNullOrWhiteSpace(baseUnit?.UnitName) ? "-" : baseUnit!.UnitName!,
                    WarehouseName: UnknownIfBlank(warehouseNames.GetValueOrDefault(s.WarehouseId)),
                    CurrentStock: s.Quantity,
                    ReorderLevel: product?.ReorderLevel ?? 0m,
                    PurchasePrice: cost,
                    TotalValue: totalValue,
                    // G4: رقم المستودع + مستويات وحدات الصنف + اسم الوحدة الأساسية (التفكيك يُبنى في الشاشة)
                    WarehouseId: s.WarehouseId,
                    UnitLevels: BuildUnitLevels(unitsByProduct, s.ProductId),
                    BaseUnitName: baseUnit?.UnitName
                );
            })
            .OrderBy(r => r.WarehouseName)
            .ThenBy(r => r.ProductName)
            .ToList();
    }

    public async Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync(int? warehouseId, CancellationToken ct)
    {
        // G7-F3 (RULE-N251): شرط Quantity <= Product.ReorderLevel كان على وصلة مفلترة (Product.IsActive)
        // فيُسقط الأصناف المعطّلة صامتاً — صار صريحاً بعد قراءة ReorderLevel عبر IgnoreQueryFilters.
        // ملاحظة: هذا يوسّع التقرير ليشمل الصنف المعطّل إن تحقق شرط النقص (مقصود — لا استبعاد صامت).
        var query = _context.WarehouseStocks
            .AsNoTracking()
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == warehouseId.Value);

        var allStocks = await query
            .Select(s => new { s.ProductId, s.WarehouseId, s.Quantity })
            .ToListAsync(ct);

        if (allStocks.Count == 0)
            return new List<LowStockReportDto>();

        var productIds = allStocks.Select(s => s.ProductId).Distinct().ToList();
        var productsById = await GetProductLookupsAsync(productIds, ct);
        var categoryNames = await GetCategoryNamesAsync(
            productsById.Values.Select(p => p.CategoryId).Distinct().ToList(), ct);
        var warehouseNames = await GetWarehouseNamesAsync(
            allStocks.Select(s => s.WarehouseId).Distinct().ToList(), ct);

        var stocks = allStocks
            .Where(s => productsById.TryGetValue(s.ProductId, out var lookupProduct)
                        && lookupProduct.ReorderLevel > 0m
                        && s.Quantity <= lookupProduct.ReorderLevel)
            .ToList();

        if (stocks.Count == 0)
            return new List<LowStockReportDto>();

        var lowProductIds = stocks.Select(s => s.ProductId).Distinct().ToList();
        var unitsByProduct = await GetProductUnitsAsync(lowProductIds, ct);

        return stocks.Select(s =>
        {
            var product = productsById[s.ProductId];
            var deficit = product.ReorderLevel - s.Quantity;
            var categoryName = categoryNames.TryGetValue(product.CategoryId, out var foundCategory)
                ? foundCategory
                : null;

            // F-07 (RULE-N208): تفكيك النقص من **أكبر** وحدة مشتقة (Factor > 1) إلى الوحدة الأساسية،
            // والباقي بالوحدة الأساسية — والسقوط للوحدة الأساسية (Factor = 1) عند عدم وجود وحدة مشتقة
            var units = unitsByProduct.GetValueOrDefault(s.ProductId) ?? new List<ProductUnitInfo>();
            var baseUnit = units.FirstOrDefault(u => u.IsBaseUnit) ?? units.FirstOrDefault();
            var wholesaleUnit = units
                .Where(u => !u.IsBaseUnit && u.Factor > 1m)
                .OrderByDescending(u => u.Factor)
                .FirstOrDefault();

            var factor = wholesaleUnit?.Factor ?? 1m;
            var boxes = factor > 1m ? Math.Floor(deficit / factor) : 0m;
            var remainder = factor > 1m ? RoundQuantity(deficit - boxes * factor) : RoundQuantity(deficit);

            return new LowStockReportDto(
                ProductId: s.ProductId,
                ProductName: UnknownIfBlank(product.Name),
                CategoryName: UnknownIfBlank(categoryName, "غير مصنف"),
                WarehouseName: UnknownIfBlank(warehouseNames.GetValueOrDefault(s.WarehouseId)),
                CurrentRetailQty: s.Quantity,
                ReorderLevelRetailQty: product.ReorderLevel,
                DeficitRetailQty: deficit,
                SuggestedWholesaleBoxes: boxes,
                SuggestedRetailRemainder: remainder,
                WholesaleUnitName: wholesaleUnit != null && !string.IsNullOrWhiteSpace(wholesaleUnit.UnitName) ? wholesaleUnit.UnitName! : "-",
                RetailUnitName: baseUnit != null && !string.IsNullOrWhiteSpace(baseUnit.UnitName) ? baseUnit.UnitName! : "-",
                ConversionFactor: factor
            );
        }).ToList();
    }

    public async Task<IEnumerable<CustomerFinancialBalanceDto>> GetCustomerBalancesReportAsync(int? customerId, CancellationToken ct)
    {
        // G8-F2 (M): العميل المعطَّل لا يسقط من «أرصدة العملاء» — قراءة بلا فلتر IsActive العام (IgnoreQueryFilters)
        // مطابقةً لكشف الحساب/الأعمار؛ الحركات تبقى من المستندات المرحّلة فقط.
        var query = _context.Customers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AsQueryable();

        if (customerId.HasValue)
            query = query.Where(c => c.Id == customerId.Value);

        var customers = await query
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        if (customers.Count == 0)
            return new List<CustomerFinancialBalanceDto>();

        var customerIds = customers.Select(c => c.Id).ToList();

        // F-07: كل الأرصدة من المستندات المرحّلة فقط (Status == Posted)
        var salesByCustomer = await _context.SalesInvoices
            .AsNoTracking()
            .Where(i => i.Status == InvoiceStatus.Posted && customerIds.Contains(i.CustomerId))
            .GroupBy(i => i.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalSales = g.Sum(i => i.NetTotal),
                TotalCredit = g.Sum(i => i.NetTotal - i.PaidAmount)
            })
            .ToDictionaryAsync(x => x.CustomerId, ct);

        var returnsByCustomer = await _context.SalesReturns
            .AsNoTracking()
            .Where(r => r.Status == InvoiceStatus.Posted && customerIds.Contains(r.CustomerId))
            .GroupBy(r => r.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalReturns = g.Sum(r => r.TotalAmount - r.ReturnedDiscountAmount + r.ReturnedChargeAmount)
            })
            .ToDictionaryAsync(x => x.CustomerId, ct);

        var receiptsByCustomer = await _context.CustomerReceipts
            .AsNoTracking()
            .Where(r => r.Status == InvoiceStatus.Posted && customerIds.Contains(r.CustomerId))
            .GroupBy(r => r.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalPayments = g.Sum(r => r.Amount)
            })
            .ToDictionaryAsync(x => x.CustomerId, ct);

        // TASK-088 (T3): العكوس المرحّلة المرتبطة بالعميل — صرف للعميل فيعكس أثر سند القبض (يُضاف للرصيد المدين).
        var reversalsByCustomer = await _context.CashReversals
            .AsNoTracking()
            .Where(r => r.Status == InvoiceStatus.Posted
                     && r.Direction == CashReversalDirection.CustomerReceiptReversal
                     && customerIds.Contains(r.PartyId))
            .GroupBy(r => r.PartyId)
            .Select(g => new
            {
                CustomerId = g.Key,
                TotalReversals = g.Sum(r => r.Amount)
            })
            .ToDictionaryAsync(x => x.CustomerId, ct);

        return customers.Select(c =>
        {
            var totalSales = RoundMoney(salesByCustomer.TryGetValue(c.Id, out var sale) ? sale.TotalSales : 0m);
            var totalCredit = RoundMoney(salesByCustomer.TryGetValue(c.Id, out var credit) ? credit.TotalCredit : 0m);
            var totalReturns = RoundMoney(returnsByCustomer.TryGetValue(c.Id, out var ret) ? ret.TotalReturns : 0m);
            var totalReceipts = RoundMoney(receiptsByCustomer.TryGetValue(c.Id, out var receipt) ? receipt.TotalPayments : 0m);
            var totalReversals = RoundMoney(reversalsByCustomer.TryGetValue(c.Id, out var reversal) ? reversal.TotalReversals : 0m);
            // TASK-088 (T3 — مطابقة MockReportDesktopService · G8-F2): صافي المدفوعات = المقبوض − العكوس المرحّلة
            // (نفس دلالة المورّد أدناه: paidToSupplier − reversedPayments) ⇒ TotalCredit − TotalReturns − TotalPayments = CurrentBalance.
            var totalPayments = RoundMoney(totalReceipts - totalReversals);

            // F-07: الرصيد الحالي = صافي الذمة (الآجل) − مرتجعات − صافي المدفوعات (المستندات المرحّلة فقط)
            // مطابقة لـ PartyBalanceCalculator في Business (لا يمكن لـDataAccess استدعاؤه):
            // Σ Posted SalesInvoices (NetTotal − PaidAmount) − Σ Posted SalesReturns net
            // − (Σ Posted CustomerReceipts.Amount − Σ Posted CashReversals (CustomerReceiptReversal).Amount)
            var currentBalance = RoundMoney(totalCredit - totalReturns - totalPayments);

            return new CustomerFinancialBalanceDto(
                CustomerId: c.Id,
                CustomerName: c.Name,
                // التقرير كلي بلا فترة زمنية: لا رصيد افتتاحي منفصل — كل الحركات داخلة في الأرصدة الجارية
                OpeningBalance: 0m,
                TotalSales: totalSales,
                TotalReturns: totalReturns,
                TotalPayments: totalPayments,
                TotalCredit: totalCredit,
                CurrentBalance: currentBalance,
                Phone: c.Phone,
                GroupName: null,
                CreditLimit: c.CreditLimit
            );
        }).ToList();
    }

    public async Task<IEnumerable<SupplierBalanceReportDto>> GetSupplierBalancesReportAsync(int? supplierId, CancellationToken ct)
    {
        // G8-F2 (M): المورّد المعطَّل لا يسقط من «أرصدة الموردين» — قراءة بلا فلتر IsActive العام (IgnoreQueryFilters)
        var query = _context.Suppliers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AsQueryable();

        if (supplierId.HasValue)
            query = query.Where(s => s.Id == supplierId.Value);

        var suppliers = await query
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

        if (suppliers.Count == 0)
            return new List<SupplierBalanceReportDto>();

        var supplierIds = suppliers.Select(s => s.Id).ToList();

        var purchasesBySupplier = await _context.PurchaseInvoices
            .AsNoTracking()
            .Where(i => i.Status == InvoiceStatus.Posted && supplierIds.Contains(i.SupplierId))
            .GroupBy(i => i.SupplierId)
            .Select(g => new
            {
                SupplierId = g.Key,
                TotalPurchases = g.Sum(i => i.NetTotal),
                UnpaidTotal = g.Sum(i => i.NetTotal - i.PaidAmount)
            })
            .ToDictionaryAsync(x => x.SupplierId, ct);

        var returnsBySupplier = await _context.PurchaseReturns
            .AsNoTracking()
            .Where(r => r.Status == InvoiceStatus.Posted && supplierIds.Contains(r.SupplierId))
            .GroupBy(r => r.SupplierId)
            .Select(g => new
            {
                SupplierId = g.Key,
                TotalReturns = g.Sum(r => r.TotalAmount - r.ReturnedDiscountAmount + r.ReturnedChargeAmount)
            })
            .ToDictionaryAsync(x => x.SupplierId, ct);

        // F-07: سندات الصرف المرحّلة فقط (كان الفلتر Status == Posted مفقوداً)
        var paymentsBySupplier = await _context.SupplierPayments
            .AsNoTracking()
            .Where(p => p.Status == InvoiceStatus.Posted && supplierIds.Contains(p.SupplierId))
            .GroupBy(p => p.SupplierId)
            .Select(g => new
            {
                SupplierId = g.Key,
                TotalPayments = g.Sum(p => p.Amount)
            })
            .ToDictionaryAsync(x => x.SupplierId, ct);

        // TASK-088 (T4): العكوس المرحّلة المرتبطة بالمورّد — قبض من المورّد فيخصم من صافي المدفوعات (يزيد المستحق).
        var reversalsBySupplier = await _context.CashReversals
            .AsNoTracking()
            .Where(r => r.Status == InvoiceStatus.Posted
                     && r.Direction == CashReversalDirection.SupplierPaymentReversal
                     && supplierIds.Contains(r.PartyId))
            .GroupBy(r => r.PartyId)
            .Select(g => new
            {
                SupplierId = g.Key,
                TotalReversals = g.Sum(r => r.Amount)
            })
            .ToDictionaryAsync(x => x.SupplierId, ct);

        return suppliers.Select(s =>
        {
            var totalPurchases = RoundMoney(purchasesBySupplier.TryGetValue(s.Id, out var purchase) ? purchase.TotalPurchases : 0m);
            var unpaidPurchases = RoundMoney(purchasesBySupplier.TryGetValue(s.Id, out var unpaid) ? unpaid.UnpaidTotal : 0m);
            var totalReturns = RoundMoney(returnsBySupplier.TryGetValue(s.Id, out var ret) ? ret.TotalReturns : 0m);
            var paidToSupplier = RoundMoney(paymentsBySupplier.TryGetValue(s.Id, out var payment) ? payment.TotalPayments : 0m);
            var reversedPayments = RoundMoney(reversalsBySupplier.TryGetValue(s.Id, out var reversal) ? reversal.TotalReversals : 0m);
            // TASK-088 (T4 — مطابقة MockReportDesktopService): صافي المدفوعات = المدفوع − العكوس المرحّلة.
            var totalPayments = RoundMoney(paidToSupplier - reversedPayments);
            var totalDebit = RoundMoney(totalReturns + totalPayments);

            // F-07: الرصيد الحالي = Σ(NetTotal − PaidAmount) − مرتجعات − صافي المدفوعات (المستندات المرحّلة فقط)
            // مطابقة لـ PartyBalanceCalculator في Business (لا يمكن لـDataAccess استدعاؤه)
            var currentBalance = RoundMoney(unpaidPurchases - totalReturns - totalPayments);

            return new SupplierBalanceReportDto(
                SupplierId: s.Id,
                SupplierName: s.Name,
                // التقرير كلي بلا فترة زمنية: لا رصيد افتتاحي منفصل — كل الحركات داخلة في الأرصدة الجارية
                OpeningBalance: 0m,
                TotalPurchases: totalPurchases,
                TotalReturns: totalReturns,
                TotalPayments: totalPayments,
                TotalDebit: totalDebit,
                CurrentBalance: currentBalance
            );
        }).ToList();
    }

    public async Task<IEnumerable<ProductMovementReportDto>> GetProductMovementsReportAsync(int? productId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var query = _context.InventoryTransactionLines
            .AsNoTracking()
            .AsQueryable();

        // F-23: null = كل الأصناف — الحساب والترشيح بنطاق التاريخ يجريان بعد جلب التاريخ كاملاً
        if (productId.HasValue)
            query = query.Where(tl => tl.ProductUnit!.ProductId == productId.Value);

        var rawData = await query
            .OrderBy(tl => tl.InventoryTransaction!.CreatedAt)
            .ThenBy(tl => tl.InventoryTransaction!.Id)
            .ThenBy(tl => tl.Id)
            .Select(tl => new
            {
                tl.InventoryTransaction!.CreatedAt,
                TransactionId = tl.InventoryTransaction!.Id,
                LineId = tl.Id,
                ProductId = tl.ProductUnit!.ProductId,
                ProductUnitId = tl.ProductUnitId,
                Factor = tl.ProductUnit!.Factor,
                // G7-F3 (RULE-N251): اسم المستودع لا يُقرأ من الملاحة المفلترة — يُقرأ بالمعرّف عبر IgnoreQueryFilters أدناه
                WarehouseId = tl.InventoryTransaction.WarehouseId,
                MovementType = tl.InventoryTransaction.MovementType,
                ReferenceType = tl.InventoryTransaction.ReferenceType,
                ReferenceId = tl.InventoryTransaction.ReferenceId,
                tl.Quantity
            })
            .ToListAsync(ct);

        var warehouseNames = await GetWarehouseNamesAsync(
            rawData.Select(x => x.WarehouseId).Distinct().ToList(), ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // RULE-N225: إشارة حركة التسوية/الرصيد الافتتاحي تُشتق من فرق سطر التسوية (الأصل مقابل الإلغاء)
        var adjustmentSigns = await GetAdjustmentSignsAsync(
            rawData.Select(x => new AdjustmentSignProbe(
                x.TransactionId, x.LineId, x.MovementType, x.ReferenceType, x.ReferenceId,
                x.ProductUnitId, x.Quantity)).ToList(), ct);

        // F-23: الرصيد الجاري يُحسب على كل التاريخ تصاعدياً (لكل صنف) ثم يُرشَّح للعرض فقط
        // (كان يُحسب داخل الفلتر ثم يُعرض تنازلياً فتنقلب القيم) — العرض تنازلي بلا قلب للحساب
        // RULE-N207: الكمية تُحوَّل إلى الوحدة الأساسية (Quantity × Factor) والرصيد بوحدة الأساس
        var balancesByProduct = new Dictionary<int, decimal>();
        var rows = new List<(DateTime CreatedAt, ProductMovementReportDto Row)>(rawData.Count);

        foreach (var item in rawData)
        {
            var factor = item.Factor > 0m ? item.Factor : 1m;
            var baseQuantity = RoundQuantity(item.Quantity * factor);
            var quantityChange = adjustmentSigns.TryGetValue((item.TransactionId, item.LineId), out var adjustmentSign)
                ? RoundQuantity(adjustmentSign * baseQuantity)
                : SignedQuantityChange(item.MovementType, baseQuantity);
            var runningBalance = RoundQuantity(balancesByProduct.GetValueOrDefault(item.ProductId, 0m) + quantityChange);
            balancesByProduct[item.ProductId] = runningBalance;

            if (fromDate.HasValue && item.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && item.CreatedAt >= toExclusive.Value) continue;

            rows.Add((item.CreatedAt, new ProductMovementReportDto(
                Date: item.CreatedAt,
                WarehouseName: UnknownIfBlank(warehouseNames.GetValueOrDefault(item.WarehouseId)),
                MovementType: GetInventoryTransactionTypeArabic(item.MovementType),
                ReferenceNo: $"{GetInventoryReferenceTypeArabic(item.ReferenceType) ?? GetInventoryTransactionTypeArabic(item.MovementType)} #{item.ReferenceId}",
                QuantityChange: quantityChange,
                QuantityAfter: runningBalance,
                ProductId: item.ProductId,
                ReferenceId: item.ReferenceId ?? 0
            )));
        }

        return rows
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.Row)
            .ToList();
    }

    public async Task<List<StockBalanceReportDto>> GetStockBalanceReportAsync(int? warehouseId, CancellationToken ct)
    {
        _logger.LogInformation("Fetching stock balance report for warehouse: {WarehouseId}", warehouseId);

        // G7-F3 (RULE-N251): لا Include على ملاحة مفلترة (Product/Warehouse/ProductCategory) —
        // تُقرأ الصفوف ثم تُقرأ الأسماء/التصنيفات بمفاتيح المعرّفات عبر IgnoreQueryFilters.
        var query = _context.WarehouseStocks
            .AsNoTracking()
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(ws => ws.WarehouseId == warehouseId.Value);

        var stocks = await query
            .Select(ws => new { ws.ProductId, ws.WarehouseId, ws.Quantity })
            .ToListAsync(ct);

        if (stocks.Count == 0)
            return new List<StockBalanceReportDto>();

        var productIds = stocks.Select(ws => ws.ProductId).Distinct().ToList();
        var productsById = await GetProductLookupsAsync(productIds, ct);
        var categoryNames = await GetCategoryNamesAsync(
            productsById.Values.Select(p => p.CategoryId).Distinct().ToList(), ct);
        var warehouseNames = await GetWarehouseNamesAsync(
            stocks.Select(ws => ws.WarehouseId).Distinct().ToList(), ct);

        var batchValues = await GetWeightedBatchValuesAsync(productIds, ct);
        // G4: وحدات الأصناف مع أسماء الوحدات (تُقرأ من ProductUnits لا من ملاحة مفلترة)
        var unitsByProduct = await GetProductUnitsAsync(productIds, ct);

        return stocks
            .Select(ws =>
            {
                productsById.TryGetValue(ws.ProductId, out var product);
                var baseUnit = FindBaseUnit(unitsByProduct, ws.ProductId);
                var baseUnitCost = baseUnit?.CostPrice ?? 0m;
                var categoryName = product != null
                                   && categoryNames.TryGetValue(product.CategoryId, out var foundCategory)
                    ? foundCategory
                    : null;

                // F-07: التكلفة والقيمة من متوسط مرجّح لدفعات المخزون المتبقية، وإلا سعر تكلفة الوحدة الأساسية
                decimal cost;
                decimal totalValue;
                if (batchValues.TryGetValue((ws.ProductId, ws.WarehouseId), out var batchValue))
                {
                    cost = batchValue.UnitCost;
                    totalValue = batchValue.TotalValue;
                }
                else
                {
                    cost = RoundMoney(baseUnitCost);
                    totalValue = RoundMoney(ws.Quantity * cost);
                }

                return new StockBalanceReportDto(
                    ProductId: ws.ProductId,
                    ProductName: UnknownIfBlank(product?.Name),
                    CategoryName: categoryName,
                    WarehouseId: ws.WarehouseId,
                    WarehouseName: UnknownIfBlank(warehouseNames.GetValueOrDefault(ws.WarehouseId)),
                    CurrentStock: ws.Quantity,
                    ReorderLevel: product?.ReorderLevel ?? 0m,
                    Cost: cost,
                    TotalValue: totalValue,
                    // G4: مستويات وحدات الصنف + اسم الوحدة الأساسية (التفكيك يُبنى في الشاشة)
                    UnitLevels: BuildUnitLevels(unitsByProduct, ws.ProductId),
                    BaseUnitName: baseUnit?.UnitName
                );
            })
            .OrderBy(r => r.WarehouseName)
            .ThenBy(r => r.ProductName)
            .ToList();
    }

    public async Task<List<WarehouseMovementReportDto>> GetWarehouseMovementsAsync(
        int? warehouseId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        _logger.LogInformation("Fetching warehouse movements — warehouseId: {Id}, from: {From}, to: {To}",
            warehouseId, from, to);

        var query = _context.InventoryTransactionLines
            .AsNoTracking()
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(tl => tl.InventoryTransaction!.WarehouseId == warehouseId.Value);

        // F-21: تُجلب كل حركات المستودع (بلا فلتر تاريخ في الاستعلام) لأن رصيد ما قبل from جزء من الحساب
        var items = await query
            .OrderBy(tl => tl.InventoryTransaction!.CreatedAt)
            .ThenBy(tl => tl.InventoryTransaction!.Id)
            .ThenBy(tl => tl.Id)
            .Select(tl => new
            {
                tl.InventoryTransaction!.CreatedAt,
                TransactionId = tl.InventoryTransaction!.Id,
                LineId = tl.Id,
                ProductId = tl.ProductUnit!.ProductId,
                ProductUnitId = tl.ProductUnitId,
                Factor = tl.ProductUnit!.Factor,
                // G7-F3 (RULE-N251): الأسماء تُقرأ بمفاتيح المعرّفات عبر IgnoreQueryFilters أدناه
                // (لا ملاحة Product/Warehouse مفلترة بـIsActive)
                MovementType = tl.InventoryTransaction.MovementType,
                tl.Quantity,
                ReferenceType = tl.InventoryTransaction.ReferenceType,
                ReferenceId = tl.InventoryTransaction.ReferenceId,
                WarehouseId = tl.InventoryTransaction.WarehouseId
            })
            .ToListAsync(ct);

        var productLookups = await GetProductLookupsAsync(
            items.Select(x => x.ProductId).Distinct().ToList(), ct);
        var warehouseNames = await GetWarehouseNamesAsync(
            items.Select(x => x.WarehouseId).Distinct().ToList(), ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // RULE-N225: إشارة حركة التسوية/الرصيد الافتتاحي تُشتق من فرق سطر التسوية (الأصل مقابل الإلغاء)
        var adjustmentSigns = await GetAdjustmentSignsAsync(
            items.Select(x => new AdjustmentSignProbe(
                x.TransactionId, x.LineId, x.MovementType, x.ReferenceType, x.ReferenceId,
                x.ProductUnitId, x.Quantity)).ToList(), ct);

        // F-21: الرصيد قبل/بعد يُحسب تصاعدياً على كل التاريخ (بما فيه ما قبل from كرصيد افتتاحي)،
        // ثم يُرشَّح نطاق العرض؛ والعرض تنازلياً بعده بلا قلب للقيم المحسوبة
        // RULE-N207: الكمية تُحوَّل إلى الوحدة الأساسية (Quantity × Factor) والرصيد بوحدة الأساس
        var balances = new Dictionary<(int ProductId, short WarehouseId), decimal>();
        var rows = new List<(DateTime CreatedAt, WarehouseMovementReportDto Row)>(items.Count);

        foreach (var im in items)
        {
            var key = (im.ProductId, im.WarehouseId);
            var before = RoundQuantity(balances.GetValueOrDefault(key, 0m));
            var factor = im.Factor > 0m ? im.Factor : 1m;
            var baseQuantity = RoundQuantity(im.Quantity * factor);
            var change = adjustmentSigns.TryGetValue((im.TransactionId, im.LineId), out var adjustmentSign)
                ? RoundQuantity(adjustmentSign * baseQuantity)
                : SignedQuantityChange(im.MovementType, baseQuantity);
            var after = RoundQuantity(before + change);
            balances[key] = after;

            if (fromDate.HasValue && im.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && im.CreatedAt >= toExclusive.Value) continue;

            rows.Add((im.CreatedAt, new WarehouseMovementReportDto(
                Date: im.CreatedAt,
                ProductId: im.ProductId,
                ProductName: UnknownIfBlank(productLookups.GetValueOrDefault(im.ProductId)?.Name),
                WarehouseName: UnknownIfBlank(warehouseNames.GetValueOrDefault(im.WarehouseId)),
                MovementType: GetInventoryTransactionTypeArabic(im.MovementType),
                QuantityChange: change,
                QuantityBefore: before,
                QuantityAfter: after,
                ReferenceType: GetInventoryReferenceTypeArabic(im.ReferenceType),
                ReferenceId: im.ReferenceId
            )));
        }

        return rows
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.Row)
            .ToList();
    }

    // ─────────────────────────────────────────────────────────────────────
    // Detailed Stock Ledger
    // ─────────────────────────────────────────────────────────────────────
    public async Task<List<DetailedStockLedgerDto>> GetDetailedStockLedgerAsync(
        int? productId, int? warehouseId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        _logger.LogInformation("Fetching detailed stock ledger — productId: {ProductId}, warehouseId: {WhId}, from: {From}, to: {To}",
            productId, warehouseId, from, to);

        var query = _context.InventoryTransactionLines
            .AsNoTracking()
            .AsQueryable();

        if (productId.HasValue)
            query = query.Where(tl => tl.ProductUnit!.ProductId == productId.Value);

        if (warehouseId.HasValue)
            query = query.Where(tl => tl.InventoryTransaction!.WarehouseId == warehouseId.Value);

        // F-22: لا فلتر تاريخ في الاستعلام — الرصيد الجاري يُحسب على كل التاريخ ثم يُرشَّح نطاق العرض
        var rawData = await query
            .OrderBy(tl => tl.InventoryTransaction!.CreatedAt)
            .ThenBy(tl => tl.InventoryTransaction!.Id)
            .ThenBy(tl => tl.Id)
            .Select(tl => new
            {
                tl.InventoryTransaction!.CreatedAt,
                tl.InventoryTransaction.TransactionNo,
                TransactionId = tl.InventoryTransaction!.Id,
                LineId = tl.Id,
                MovementType = tl.InventoryTransaction.MovementType,
                tl.InventoryTransaction.ReferenceType,
                tl.InventoryTransaction.ReferenceId,
                ProductId = tl.ProductUnit!.ProductId,
                ProductUnitId = tl.ProductUnitId,
                Factor = tl.ProductUnit!.Factor,
                WarehouseId = tl.InventoryTransaction.WarehouseId,
                tl.Quantity,
                tl.UnitCost,
                tl.InventoryTransaction.CreatedByUserName
            })
            .ToListAsync(ct);

        // G7-F3 / E-M5: اسم الصنف يُقرأ بمفاتيح المعرّفات عبر IgnoreQueryFilters (لا ملاحة مفلترة — RULE-N251)
        var productLookups = await GetProductLookupsAsync(
            rawData.Select(r => r.ProductId).Distinct().ToList(), ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // RULE-N225: إشارة حركة التسوية/الرصيد الافتتاحي تُشتق من فرق سطر التسوية (الأصل مقابل الإلغاء)
        var adjustmentSigns = await GetAdjustmentSignsAsync(
            rawData.Select(x => new AdjustmentSignProbe(
                x.TransactionId, x.LineId, x.MovementType, x.ReferenceType, x.ReferenceId,
                x.ProductUnitId, x.Quantity)).ToList(), ct);

        // Compute running balance per (ProductId, WarehouseId) — تصاعدياً على كل التاريخ
        // RULE-N207: الكميات بالوحدة الأساسية (Quantity × Factor)، والتكلفة تُعرض بتكلفة وحدة الأساس
        var balances = new Dictionary<(int ProductId, short WarehouseId), decimal>();
        var ledger = new List<DetailedStockLedgerDto>(rawData.Count);

        foreach (var r in rawData)
        {
            var key = (r.ProductId, r.WarehouseId);
            var before = RoundQuantity(balances.GetValueOrDefault(key, 0m));
            var factor = r.Factor > 0m ? r.Factor : 1m;
            var baseQuantity = RoundQuantity(r.Quantity * factor);
            var change = adjustmentSigns.TryGetValue((r.TransactionId, r.LineId), out var adjustmentSign)
                ? RoundQuantity(adjustmentSign * baseQuantity)
                : SignedQuantityChange(r.MovementType, baseQuantity);
            var after = RoundQuantity(before + change);
            balances[key] = after;

            if (fromDate.HasValue && r.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && r.CreatedAt >= toExclusive.Value) continue;

            var refNo = r.TransactionNo.ToString();
            // G7-F3: نص عربي لنوع المرجع (لا ToString الإنجليزية) مع السقوط لنوع الحركة العربي
            var refType = GetInventoryReferenceTypeArabic(r.ReferenceType)
                          ?? GetInventoryTransactionTypeArabic(r.MovementType);
            var unitCost = RoundMoney(r.UnitCost / factor);
            var totalCost = RoundMoney(r.Quantity * r.UnitCost);

            ledger.Add(new DetailedStockLedgerDto(
                r.CreatedAt,
                refNo,
                refType,
                GetInventoryTransactionTypeArabic(r.MovementType),
                before,
                change,
                after,
                unitCost,
                totalCost,
                r.CreatedByUserName,
                r.ProductId,
                r.ReferenceId ?? 0,
                UnknownIfBlank(productLookups.GetValueOrDefault(r.ProductId)?.Name)
            ));
        }

        return ledger;
    }

    // ─────────────────────────────────────────────────────────────────────
    // Returns Report
    // ─────────────────────────────────────────────────────────────────────
    public async Task<List<ReturnsReportDto>> GetReturnsReportAsync(
        string? returnType, DateTime? from, DateTime? to, int? productId, CancellationToken ct)
    {
        _logger.LogInformation("Fetching returns report — returnType: {Type}, from: {From}, to: {To}, productId: {ProductId}",
            returnType, from, to, productId);

        var result = new List<ReturnsReportDto>();

        // Sales returns (unless filtering to Purchases only)
        if (string.IsNullOrEmpty(returnType) || returnType == "Sales")
        {
            // G7-F3 (RULE-N251): أُزيلت Include على Customer/Product (ملاحات مفلترة بـIsActive) —
            // تُقرأ الأسماء بمفاتيح المعرّفات عبر IgnoreQueryFilters أدناه فلا يسقط عميل/صنف معطّل.
            var salesQuery = _context.SalesReturnLines
                .Where(srl => srl.SalesReturn!.Status == InvoiceStatus.Posted)
                .AsQueryable();

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                salesQuery = salesQuery.Where(srl => srl.SalesReturn!.ReturnDate >= fromDate);
            }
            if (to.HasValue)
            {
                // F-15/F-16: حد أعلى آمن شامل لليوم الأخير وبلا AddDays عند DateTime.MaxValue
                var toExclusive = EndOfDayExclusive(to.Value);
                salesQuery = salesQuery.Where(srl => srl.SalesReturn!.ReturnDate < toExclusive);
            }
            if (productId.HasValue)
                salesQuery = salesQuery.Where(srl => srl.SalesInvoiceLine!.ProductId == productId.Value);

            var salesData = await salesQuery
                .Select(srl => new
                {
                    ReturnId = srl.SalesReturn!.Id,
                    ReturnNo = srl.SalesReturn!.ReturnNo,
                    srl.SalesReturn.ReturnDate,
                    CustomerId = srl.SalesReturn.CustomerId,
                    ProductId = srl.SalesInvoiceLine!.ProductId,
                    srl.Quantity,
                    Factor = srl.SalesInvoiceLine!.ProductUnit!.Factor,
                    srl.Amount,
                    srl.SalesReturn.ReturnReason,
                    srl.SalesReturn.Notes
                })
                .ToListAsync(ct);

            var salesCustomerIds = salesData.Select(s => s.CustomerId).Distinct().ToList();
            var salesCustomerNames = salesCustomerIds.Count == 0
                ? new Dictionary<int, string>()
                : await _context.Customers
                    .AsNoTracking()
                    .IgnoreQueryFilters()
                    .Where(c => salesCustomerIds.Contains(c.Id))
                    .Select(c => new { c.Id, c.Name })
                    .ToDictionaryAsync(c => c.Id, c => c.Name, ct);

            var salesProductLookups = await GetProductLookupsAsync(
                salesData.Select(s => s.ProductId).Distinct().ToList(), ct);

            // RULE-N207: الكمية المعروضة بوحدة الأساس (Quantity × Factor) — التحويل في الذاكرة
            foreach (var s in salesData)
            {
                var factor = s.Factor > 0m ? s.Factor : 1m;
                salesCustomerNames.TryGetValue(s.CustomerId, out var customerName);
                salesProductLookups.TryGetValue(s.ProductId, out var product);

                result.Add(new ReturnsReportDto(
                    s.ReturnNo.ToString(),
                    s.ReturnDate,
                    "مبيعات",
                    UnknownIfBlank(customerName),
                    UnknownIfBlank(product?.Name),
                    RoundQuantity(s.Quantity * factor),
                    s.Amount,
                    string.IsNullOrWhiteSpace(s.ReturnReason) ? s.Notes : s.ReturnReason,
                    "مرحل", // الاستعلام مقيد بـ Status == Posted — لا فرع «مسودة»
                    ReturnId: s.ReturnId,
                    PartyId: s.CustomerId,
                    ProductId: s.ProductId
                ));
            }
        }

        // Purchase returns (unless filtering to Sales only)
        if (string.IsNullOrEmpty(returnType) || returnType == "Purchases")
        {
            // G7-F3 (RULE-N251): أُزيلت Include على Supplier/Product (ملاحات مفلترة بـIsActive) —
            // تُقرأ الأسماء بمفاتيح المعرّفات عبر IgnoreQueryFilters أدناه فلا يسقط مورّد/صنف معطّل.
            var purchaseQuery = _context.PurchaseReturnLines
                .Where(prl => prl.PurchaseReturn!.Status == InvoiceStatus.Posted)
                .AsQueryable();

            if (from.HasValue)
            {
                var fromDate = DateOnly.FromDateTime(from.Value.Date);
                purchaseQuery = purchaseQuery.Where(prl => prl.PurchaseReturn!.ReturnDate >= fromDate);
            }
            if (to.HasValue)
            {
                // F-15: ReturnDate نوعه DateOnly ⇒ مقارنة بالتاريخ وحده شاملة لليوم الأخير وبلا AddDays
                var toDate = DateOnly.FromDateTime(to.Value.Date);
                purchaseQuery = purchaseQuery.Where(prl => prl.PurchaseReturn!.ReturnDate <= toDate);
            }
            if (productId.HasValue)
                purchaseQuery = purchaseQuery.Where(prl => prl.PurchaseInvoiceLine!.ProductId == productId.Value);

            var purchaseData = await purchaseQuery
                .Select(prl => new
                {
                    ReturnId = prl.PurchaseReturn!.Id,
                    ReturnNo = prl.PurchaseReturn!.ReturnNo,
                    prl.PurchaseReturn.ReturnDate,
                    SupplierId = prl.PurchaseReturn.SupplierId,
                    ProductId = prl.PurchaseInvoiceLine!.ProductId,
                    prl.Quantity,
                    Factor = prl.ProductUnit!.Factor,
                    prl.Amount,
                    prl.PurchaseReturn.Notes
                })
                .ToListAsync(ct);

            var purchaseSupplierIds = purchaseData.Select(p => p.SupplierId).Distinct().ToList();
            var purchaseSupplierNames = purchaseSupplierIds.Count == 0
                ? new Dictionary<int, string>()
                : await _context.Suppliers
                    .AsNoTracking()
                    .IgnoreQueryFilters()
                    .Where(s => purchaseSupplierIds.Contains(s.Id))
                    .Select(s => new { s.Id, s.Name })
                    .ToDictionaryAsync(s => s.Id, s => s.Name, ct);

            var purchaseProductLookups = await GetProductLookupsAsync(
                purchaseData.Select(p => p.ProductId).Distinct().ToList(), ct);

            // RULE-N207: الكمية المعروضة بوحدة الأساس (Quantity × Factor) — التحويل في الذاكرة
            foreach (var p in purchaseData)
            {
                var factor = p.Factor > 0m ? p.Factor : 1m;
                purchaseSupplierNames.TryGetValue(p.SupplierId, out var supplierName);
                purchaseProductLookups.TryGetValue(p.ProductId, out var product);

                result.Add(new ReturnsReportDto(
                    p.ReturnNo.ToString(),
                    p.ReturnDate.ToDateTime(TimeOnly.MinValue),
                    "مشتريات",
                    UnknownIfBlank(supplierName),
                    UnknownIfBlank(product?.Name),
                    RoundQuantity(p.Quantity * factor),
                    p.Amount,
                    p.Notes,
                    "مرحل", // الاستعلام مقيد بـ Status == Posted — لا فرع «مسودة»
                    ReturnId: p.ReturnId,
                    PartyId: p.SupplierId,
                    ProductId: p.ProductId
                ));
            }
        }

        return result.OrderByDescending(r => r.Date).ToList();
    }

    // ─────────────────────────────────────────────────────────────────────
    // Helpers (F-07 · F-15 · F-21 · F-22 · F-23)
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>
    /// حد أعلى حصري لليوم الأخير — آمن عند <see cref="DateTime.MaxValue"/> (F-15):
    /// يُستعمل مع <c>&gt;= from.Date</c> و<c>&lt; EndOfDayExclusive(to)</c> فيشمل اليوم الأخير كاملاً.
    /// </summary>
    private static DateTime EndOfDayExclusive(DateTime value)
        => value.Date >= DateTime.MaxValue.Date ? DateTime.MaxValue : value.Date.AddDays(1);

    private static decimal RoundMoney(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal RoundQuantity(decimal value)
        => Math.Round(value, 3, MidpointRounding.AwayFromZero);

    /// <summary>
    /// التغيّر الموقّع لكمية سطر حركة مخزنية — البيت الواحد داخل المستودع لهذا الحساب
    /// (كان مكرراً في ثلاثة مواضع: حركة المنتج · حركة المستودع · كشف المخزون التفصيلي).
    /// </summary>
    private static decimal SignedQuantityChange(InventoryTransactionType type, decimal quantity)
    {
        var isOutgoing = type == InventoryTransactionType.Sale
                      || type == InventoryTransactionType.TransferOut
                      || type == InventoryTransactionType.PurchaseReturn
                      || type == InventoryTransactionType.Damage
                      || type == InventoryTransactionType.InternalIssue;

        return isOutgoing ? -quantity : quantity;
    }

    private sealed record ProductUnitInfo(
        int ProductId,
        decimal Factor,
        bool IsBaseUnit,
        decimal CostPrice,
        string? UnitName);

    /// <summary>وحدات الأصناف مع اسم الوحدة وسعر التكلفة (ProductUnits JOIN Units) — تُستخدم في تقارير المخزون (F-07).</summary>
    private async Task<Dictionary<int, List<ProductUnitInfo>>> GetProductUnitsAsync(
        List<int> productIds, CancellationToken ct)
    {
        if (productIds.Count == 0)
            return new Dictionary<int, List<ProductUnitInfo>>();

        // G7-R1 (RULE-N251): لا Include/ملاحة على Unit (مفلترة بـIsActive) — وحدتها المعطَّلة كانت تُرجع
        // Unit.Name = null فتظهر «-» في تقارير المخزون؛ الأسماء تُقرأ بمفاتيح المعرّفات عبر IgnoreQueryFilters.
        var units = await _context.ProductUnits
            .AsNoTracking()
            .Where(pu => productIds.Contains(pu.ProductId))
            .Select(pu => new
            {
                pu.ProductId,
                pu.Factor,
                pu.IsBaseUnit,
                pu.CostPrice,
                pu.UnitId
            })
            .ToListAsync(ct);

        if (units.Count == 0)
            return new Dictionary<int, List<ProductUnitInfo>>();

        var unitIds = units.Select(u => u.UnitId).Distinct().ToList();
        var unitNames = await GetUnitNamesAsync(unitIds, ct);

        return units
            .GroupBy(u => u.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(u => new ProductUnitInfo(
                    u.ProductId,
                    u.Factor,
                    u.IsBaseUnit,
                    u.CostPrice,
                    unitNames.GetValueOrDefault(u.UnitId))).ToList());
    }

    private static ProductUnitInfo? FindBaseUnit(
        Dictionary<int, List<ProductUnitInfo>> unitsByProduct, int productId)
    {
        if (!unitsByProduct.TryGetValue(productId, out var units) || units.Count == 0)
            return null;

        return units.FirstOrDefault(u => u.IsBaseUnit) ?? units[0];
    }

    /// <summary>G4: مستويات وحدات الصنف (Factor > 0) — التفكيك/الترتيب/النص مسؤولية الشاشة لا الباك-إند.</summary>
    private static List<ReportUnitLevelDto> BuildUnitLevels(
        Dictionary<int, List<ProductUnitInfo>> unitsByProduct, int productId)
    {
        if (!unitsByProduct.TryGetValue(productId, out var units) || units.Count == 0)
            return new List<ReportUnitLevelDto>();

        return units
            .Where(u => u.Factor > 0m)
            .Select(u => new ReportUnitLevelDto(
                u.Factor,
                string.IsNullOrWhiteSpace(u.UnitName) ? "-" : u.UnitName!))
            .ToList();
    }

    private sealed record WeightedBatchValue(decimal UnitCost, decimal TotalValue);

    /// <summary>
    /// قيمة ومتوسط تكلفة الوحدة الأساسية المرجّح لدفعات المخزون المتبقية لكل (صنف، مستودع) — F-07.
    /// القيمة تُحسب من مجموع (الكمية المتبقية × تكلفة الوحدة) قبل تقريب سعر الوحدة (RULE-N207).
    /// </summary>
    private async Task<Dictionary<(int ProductId, short WarehouseId), WeightedBatchValue>> GetWeightedBatchValuesAsync(
        List<int>? productIds, CancellationToken ct)
    {
        if (productIds is { Count: 0 })
            return new Dictionary<(int ProductId, short WarehouseId), WeightedBatchValue>();

        var query = _context.InventoryBatches
            .AsNoTracking()
            .Where(b => b.QuantityRemaining > 0);

        if (productIds != null)
        {
            var ids = productIds;
            query = query.Where(b => ids.Contains(b.ProductId));
        }

        var rows = await query
            .GroupBy(b => new { b.ProductId, b.WarehouseId })
            .Select(g => new
            {
                g.Key.ProductId,
                g.Key.WarehouseId,
                Quantity = g.Sum(b => b.QuantityRemaining),
                Value = g.Sum(b => b.QuantityRemaining * b.UnitCost)
            })
            .ToListAsync(ct);

        return rows
            .Where(r => r.Quantity > 0m)
            .ToDictionary(
                r => (r.ProductId, r.WarehouseId),
                r => new WeightedBatchValue(
                    RoundMoney(r.Value / r.Quantity),
                    RoundMoney(r.Value)));
    }

    /// <summary>سطر حركة مخزنية مُرشَّح لاشتقاق إشارة تسوية المخزون (RULE-N225).</summary>
    private sealed record AdjustmentSignProbe(
        int TransactionId,
        int LineId,
        InventoryTransactionType MovementType,
        InventoryReferenceType? ReferenceType,
        int? ReferenceId,
        int ProductUnitId,
        decimal Quantity);

    /// <summary>سطر مستند التسوية المحفوظ (كمية المتوقع/الفعلي بوحدة الإدخال — RULE-N207/N225).</summary>
    private sealed record AdjustmentLineProbe(
        int Id,
        int InventoryAdjustmentId,
        int ProductUnitId,
        decimal ExpectedQuantity,
        decimal ActualQuantity);

    /// <summary>
    /// إشارة حركة التسوية/الرصيد الافتتاحي لكل (TransactionId, LineId) — RULE-N225.
    /// خدمة التسوية تكتب الزيادة والنقص بنفس النوع Adjustment وبكمية موجبة |delta|، والإلغاء يكتب
    /// حركة ثانية بنفس الكمية؛ فتُشتق الإشارة من فرق سطر التسوية (SignedDelta) ومن ترتيب الحركة
    /// (أصغر Id لكل مرجع = الأصل، وأي حركة أخرى = عكس). المطابقة حتمية ومستهلكة (multiset):
    /// سطور المستند الصالحة فقط (delta ≠ 0) مرتّبة بـId، والحركات مرتّبة (TransactionId ثم LineId)،
    /// وكل سطر تسوية يُستهلك مرة واحدة لكل حركة فلا يُطابَق سطران لحركة واحدة (والاستهلاك يُعاد لكل
    /// حركة لأن الإلغاء يعكس نفس سطور المستند). أي سطر بلا سطر تسوية صالح يُترك بلا إشارة فيرجع
    /// المستدعي للسلوك القديم (SignedQuantityChange).
    /// </summary>
    private async Task<Dictionary<(int TransactionId, int LineId), decimal>> GetAdjustmentSignsAsync(
        IReadOnlyList<AdjustmentSignProbe> lines, CancellationToken ct)
    {
        var signs = new Dictionary<(int TransactionId, int LineId), decimal>();

        var candidates = lines
            .Where(l => (l.MovementType == InventoryTransactionType.Adjustment
                         || l.MovementType == InventoryTransactionType.OpeningBalance)
                        && l.ReferenceType == InventoryReferenceType.Adjustment
                        && l.ReferenceId.HasValue)
            .ToList();

        if (candidates.Count == 0)
            return signs;

        var referenceIds = candidates.Select(l => l.ReferenceId!.Value).Distinct().ToList();

        // الأصل = أصغر Id لكل مستند مرجعي؛ وأي حركة أخرى لنفس المرجع = حركة إلغاء (عكس)
        var transactions = await _context.InventoryTransactions
            .AsNoTracking()
            .Where(t => t.ReferenceType == InventoryReferenceType.Adjustment
                        && t.ReferenceId.HasValue
                        && referenceIds.Contains(t.ReferenceId.Value))
            .Select(t => new { t.Id, t.ReferenceId })
            .ToListAsync(ct);

        var originalTxByReference = transactions
            .GroupBy(t => t.ReferenceId!.Value)
            .ToDictionary(g => g.Key, g => g.Min(t => t.Id));

        // تُقرأ السطور مباشرة (بلا الفلتر العام على رأس التسوية) لأن التسوية الملغاة تحتاج سطورها لاشتقاق إشارة الإلغاء
        var adjustmentLines = await _context.InventoryAdjustmentLines
            .AsNoTracking()
            .Where(l => referenceIds.Contains(l.InventoryAdjustmentId))
            .Select(l => new AdjustmentLineProbe(
                l.Id, l.InventoryAdjustmentId, l.ProductUnitId, l.ExpectedQuantity, l.ActualQuantity))
            .ToListAsync(ct);

        // تُستبعد سطور delta == 0 نهائياً (لا تصلح هدفاً للمطابقة ولا للـfallback)، والسطور مرتّبة بـId
        var validLinesByAdjustment = adjustmentLines
            .Select(l => (
                Line: l,
                Delta: InventoryAdjustmentQuantity.SignedDelta(l.ExpectedQuantity, l.ActualQuantity)))
            .Where(x => x.Delta != 0m)
            .GroupBy(x => x.Line.InventoryAdjustmentId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(x => x.Line.Id).ToList());

        // استهلاك مرة واحدة لكل سطر تسوية في كل حركة (multiset)
        var consumed = new HashSet<(int TransactionId, int AdjustmentLineId)>();

        foreach (var candidate in candidates
                     .OrderBy(c => c.TransactionId)
                     .ThenBy(c => c.LineId))
        {
            var referenceId = candidate.ReferenceId!.Value;
            if (!validLinesByAdjustment.TryGetValue(referenceId, out var docLines))
                continue;

            // أولاً: ProductUnitId + |delta| = الكمية المحفوظة (غير المستهلك)، وإلا أول سطر غير مستهلك بنفس ProductUnitId
            var match = docLines.FirstOrDefault(x =>
                !consumed.Contains((candidate.TransactionId, x.Line.Id))
                && x.Line.ProductUnitId == candidate.ProductUnitId
                && Math.Abs(x.Delta) == candidate.Quantity);
            if (match.Line is null)
            {
                match = docLines.FirstOrDefault(x =>
                    !consumed.Contains((candidate.TransactionId, x.Line.Id))
                    && x.Line.ProductUnitId == candidate.ProductUnitId);
            }
            if (match.Line is null)
                continue;

            consumed.Add((candidate.TransactionId, match.Line.Id));

            var sign = match.Delta > 0m ? 1m : -1m;
            var isReversal = originalTxByReference.TryGetValue(referenceId, out var originalTxId)
                             && candidate.TransactionId != originalTxId;
            signs[(candidate.TransactionId, candidate.LineId)] = isReversal ? -sign : sign;
        }

        return signs;
    }

    // ─────────────────────────────────────────────────────────────────────
    // G7-F3 (RULE-N251): قراءة الأسماء بـIgnoreQueryFilters بمفاتيح المعرّفات — بيوت واحدة
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>بديل عربي موحّد للفقد الحقيقي (سجل مفقود فعلاً لا سجل معطّل مستبعد بفلتر).</summary>
    private static string UnknownIfBlank(string? value, string fallback = "غير معروف")
        => string.IsNullOrWhiteSpace(value) ? fallback : value!;

    private sealed record ProductLookup(string Name, int CategoryId, decimal ReorderLevel);

    /// <summary>
    /// G7-F3 (RULE-N251): قراءة الأصناف بمفاتيح المعرّفات عبر IgnoreQueryFilters
    /// (لا سقوط صامت لصنف معطّل عند قراءة الاسم/التصنيف/حد إعادة الطلب).
    /// </summary>
    private async Task<Dictionary<int, ProductLookup>> GetProductLookupsAsync(
        IReadOnlyCollection<int> productIds, CancellationToken ct)
    {
        if (productIds.Count == 0)
            return new Dictionary<int, ProductLookup>();

        var ids = productIds.Distinct().ToList();

        var rows = await _context.Products
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new { p.Id, p.Name, p.CategoryId, p.ReorderLevel })
            .ToListAsync(ct);

        return rows.ToDictionary(
            p => p.Id,
            p => new ProductLookup(p.Name, p.CategoryId, p.ReorderLevel));
    }

    /// <summary>أسماء المستودعات بمفاتيح المعرّفات عبر IgnoreQueryFilters (لا سقوط صامت لمستودع معطّل).</summary>
    private async Task<Dictionary<short, string>> GetWarehouseNamesAsync(
        IReadOnlyCollection<short> warehouseIds, CancellationToken ct)
    {
        if (warehouseIds.Count == 0)
            return new Dictionary<short, string>();

        var ids = warehouseIds.Distinct().ToList();

        return await _context.Warehouses
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(w => ids.Contains(w.Id))
            .Select(w => new { w.Id, w.Name })
            .ToDictionaryAsync(w => w.Id, w => w.Name, ct);
    }

    /// <summary>أسماء الوحدات بمفاتيح المعرّفات عبر IgnoreQueryFilters (لا سقوط صامت لوحدة معطّلة).</summary>
    private async Task<Dictionary<short, string>> GetUnitNamesAsync(
        IReadOnlyCollection<short> unitIds, CancellationToken ct)
    {
        if (unitIds.Count == 0)
            return new Dictionary<short, string>();

        var ids = unitIds.Distinct().ToList();

        return await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(u => ids.Contains(u.Id))
            .Select(u => new { u.Id, u.Name })
            .ToDictionaryAsync(u => u.Id, u => u.Name, ct);
    }

    /// <summary>أسماء التصنيفات بمفاتيح المعرّفات عبر IgnoreQueryFilters (لا سقوط صامت لتصنيف معطّل).</summary>
    private async Task<Dictionary<int, string>> GetCategoryNamesAsync(
        IReadOnlyCollection<int> categoryIds, CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return new Dictionary<int, string>();

        var ids = categoryIds.Distinct().ToList();

        return await _context.ProductCategories
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(c => ids.Contains(c.Id))
            .Select(c => new { c.Id, c.Name })
            .ToDictionaryAsync(c => c.Id, c => c.Name, ct);
    }

    private static string GetInventoryTransactionTypeArabic(InventoryTransactionType type) => type switch
    {
        InventoryTransactionType.Purchase => "مشتريات",
        InventoryTransactionType.Sale => "مبيعات",
        InventoryTransactionType.SaleReturn => "مرتجع مبيعات",
        InventoryTransactionType.PurchaseReturn => "مرتجع مشتريات",
        InventoryTransactionType.TransferOut => "تحويل خارج",
        InventoryTransactionType.TransferIn => "تحويل داخل",
        InventoryTransactionType.Adjustment => "تسوية",
        InventoryTransactionType.Damage => "تلف",
        InventoryTransactionType.OpeningBalance => "رصيد افتتاحي",
        InventoryTransactionType.InternalIssue => "صرف داخلي",
        InventoryTransactionType.InternalReceipt => "إيراد داخلي",
        InventoryTransactionType.Count => "جرد",
        _ => type.ToString()
    };

    /// <summary>
    /// G7-F3 (RULE-N28/169): النص العربي لنوع المرجع المخزني — البيت الواحد داخل المستودع
    /// (كانت تُعرض ReferenceType.ToString() الإنجليزية في ثلاثة تقارير عربية).
    /// </summary>
    private static string? GetInventoryReferenceTypeArabic(InventoryReferenceType? type) => type switch
    {
        InventoryReferenceType.PurchaseInvoice => "فاتورة شراء",
        InventoryReferenceType.SalesInvoice => "فاتورة بيع",
        InventoryReferenceType.PurchaseReturn => "مرتجع شراء",
        InventoryReferenceType.SalesReturn => "مرتجع بيع",
        InventoryReferenceType.Transfer => "تحويل",
        InventoryReferenceType.Count => "جرد",
        InventoryReferenceType.Adjustment => "تسوية",
        null => null,
        _ => type.Value.ToString()
    };

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken ct)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var todayDateOnly = DateOnly.FromDateTime(today);
        var tomorrowDateOnly = DateOnly.FromDateTime(tomorrow);
        var monthStartDateOnly = DateOnly.FromDateTime(monthStart);

        var salesToday = await _context.SalesInvoices
            .Where(i => i.Status == InvoiceStatus.Posted && i.InvoiceDate >= today && i.InvoiceDate < tomorrow)
            .ToListAsync(ct);

        var purchasesToday = await _context.PurchaseInvoices
            .Where(i => i.Status == InvoiceStatus.Posted && i.InvoiceDate >= todayDateOnly && i.InvoiceDate < tomorrowDateOnly)
            .SumAsync(i => i.NetTotal, ct);

        var salesMonth = await _context.SalesInvoices
            .Where(i => i.Status == InvoiceStatus.Posted && i.InvoiceDate >= monthStart && i.InvoiceDate < tomorrow)
            .SumAsync(i => i.NetTotal, ct);

        var purchasesMonth = await _context.PurchaseInvoices
            .Where(i => i.Status == InvoiceStatus.Posted && i.InvoiceDate >= monthStartDateOnly && i.InvoiceDate < tomorrowDateOnly)
            .SumAsync(i => i.NetTotal, ct);

        // G7-F3 (RULE-N251): كان العدّ على وصلة Product المفلترة (IsActive) فيُسقط الأصناف المعطّلة صامتاً —
        // صار صريحاً بعد قراءة ReorderLevel عبر IgnoreQueryFilters (نفس دلالة تقرير النواقص بعد الإصلاح).
        var stockProbe = await _context.WarehouseStocks
            .AsNoTracking()
            .Select(s => new { s.ProductId, s.Quantity })
            .ToListAsync(ct);
        var stockProductIds = stockProbe.Select(s => s.ProductId).Distinct().ToList();
        var reorderByProduct = stockProductIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.Products
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(p => stockProductIds.Contains(p.Id))
                .Select(p => new { p.Id, p.ReorderLevel })
                .ToDictionaryAsync(p => p.Id, p => p.ReorderLevel, ct);
        var lowStockCount = stockProbe.Count(s =>
            reorderByProduct.TryGetValue(s.ProductId, out var reorderLevel)
            && reorderLevel > 0m
            && s.Quantity <= reorderLevel);

        var activeCustomersCount = await _context.Customers
            .CountAsync(c => c.IsActive, ct);

        var activeSuppliersCount = await _context.Suppliers
            .CountAsync(s => s.IsActive, ct);

        var totalProductsCount = await _context.Products
            .CountAsync(p => p.IsActive, ct);

        // F-07: الذمم تُحسب فعلياً من المستندات المرحّلة فقط — بنفس معادلة تقريري أرصدة العملاء والموردين
        // ومطابقة لـ PartyBalanceCalculator في Business (لا يمكن لـDataAccess استدعاؤه):
        // ذمم العملاء = Σ فواتير البيع المرحّلة (NetTotal − PaidAmount) − مرتجعات البيع المرحّلة net − سندات القبض المرحّلة
        var receivablesSales = await _context.SalesInvoices
            .Where(i => i.Status == InvoiceStatus.Posted)
            .SumAsync(i => i.NetTotal - i.PaidAmount, ct);
        var receivablesReturns = await _context.SalesReturns
            .Where(r => r.Status == InvoiceStatus.Posted)
            .SumAsync(r => r.TotalAmount - r.ReturnedDiscountAmount + r.ReturnedChargeAmount, ct);
        var receivablesReceipts = await _context.CustomerReceipts
            .Where(r => r.Status == InvoiceStatus.Posted)
            .SumAsync(r => r.Amount, ct);
        // TASK-088 (T3): العكوس المرحّلة تعكس أثر سندات القبض (صرف للعميل) ⇒ تُضاف للمستحق على العملاء.
        var receivablesReversals = await _context.CashReversals
            .Where(r => r.Status == InvoiceStatus.Posted
                     && r.Direction == CashReversalDirection.CustomerReceiptReversal)
            .SumAsync(r => r.Amount, ct);
        var totalReceivables = RoundMoney(
            receivablesSales - receivablesReturns - receivablesReceipts + receivablesReversals);

        // ذمم الموردين = Σ فواتير الشراء المرحّلة (NetTotal − PaidAmount) − مرتجعات الشراء المرحّلة net − سندات الصرف المرحّلة
        var payablesPurchases = await _context.PurchaseInvoices
            .Where(i => i.Status == InvoiceStatus.Posted)
            .SumAsync(i => i.NetTotal - i.PaidAmount, ct);
        var payablesReturns = await _context.PurchaseReturns
            .Where(r => r.Status == InvoiceStatus.Posted)
            .SumAsync(r => r.TotalAmount - r.ReturnedDiscountAmount + r.ReturnedChargeAmount, ct);
        var payablesPayments = await _context.SupplierPayments
            .Where(p => p.Status == InvoiceStatus.Posted)
            .SumAsync(p => p.Amount, ct);
        // TASK-088 (T4): عكس سند الصرف المرحّل (قبض من المورّد) يعكس أثر الدفعة ⇒ يُضاف لما للموردين.
        var payablesReversals = await _context.CashReversals
            .Where(r => r.Status == InvoiceStatus.Posted
                     && r.Direction == CashReversalDirection.SupplierPaymentReversal)
            .SumAsync(r => r.Amount, ct);
        var totalPayables = RoundMoney(
            payablesPurchases - payablesReturns - payablesPayments + payablesReversals);

        return new DashboardSummaryDto(
            salesToday.Sum(i => i.NetTotal),
            salesToday.Count,
            purchasesToday,
            lowStockCount,
            activeCustomersCount,
            activeSuppliersCount,
            totalProductsCount,
            totalReceivables,
            totalPayables,
            salesMonth,
            purchasesMonth
        );
    }
}
