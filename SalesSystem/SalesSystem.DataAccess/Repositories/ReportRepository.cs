using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.DTO;
using SalesSystem.Common.Enums;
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

        return await _context.SalesInvoices
            .Include(i => i.Customer)
            .Where(i => i.Status == InvoiceStatus.Posted &&
                        i.InvoiceDate >= startDate &&
                        i.InvoiceDate < endExclusive &&
                        (!warehouseId.HasValue || i.WarehouseId == warehouseId.Value))
            .OrderBy(i => i.InvoiceDate)
            .Select(i => new SalesReportDto(
                i.InvoiceDate,
                i.Id,
                i.Customer != null ? i.Customer.Name : "عميل نقدي",
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                i.PaidAmount,
                i.RemainingAmount
            ))
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PurchaseReportDto>> GetPurchasesReportAsync(int? warehouseId, DateTime from, DateTime to, CancellationToken ct)
    {
        var startDate = from.Date;
        // F-15/F-16: مقارنة DateOnly بالتاريخ وحده — شاملة لليوم الأخير وبلا AddDays تنفجر عند DateTime.MaxValue
        var fromDateOnly = DateOnly.FromDateTime(startDate);
        var toDateOnly = DateOnly.FromDateTime(to.Date);

        return await _context.PurchaseInvoices
            .Include(i => i.Supplier)
            .Where(i => i.Status == InvoiceStatus.Posted &&
                        i.InvoiceDate >= fromDateOnly &&
                        i.InvoiceDate <= toDateOnly &&
                        (!warehouseId.HasValue || i.WarehouseId == warehouseId.Value))
            .OrderBy(i => i.InvoiceDate)
            .Select(i => new PurchaseReportDto(
                i.InvoiceDate.ToDateTime(TimeOnly.MinValue),
                i.Id,
                i.Supplier != null ? i.Supplier.Name : "غير معروف",
                i.SubTotal,
                i.DiscountAmount,
                i.NetTotal,
                i.PaidAmount,
                i.RemainingAmount
            ))
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<StockReportDto>> GetStockReportAsync(int? warehouseId, CancellationToken ct)
    {
        var query = _context.WarehouseStocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.ProductCategory)
            .Include(s => s.Warehouse)
            .AsQueryable();

        if (warehouseId.HasValue)
        {
            query = query.Where(s => s.WarehouseId == warehouseId.Value);
        }

        var stocks = await query
            .OrderBy(s => s.Warehouse!.Name)
            .ThenBy(s => s.Product!.Name)
            .ToListAsync(ct);

        if (stocks.Count == 0)
            return new List<StockReportDto>();

        var productIds = stocks.Select(s => s.ProductId).Distinct().ToList();
        var unitsByProduct = await GetProductUnitsAsync(productIds, ct);
        var batchCosts = await GetWeightedBatchCostsAsync(productIds, ct);

        return stocks.Select(s =>
        {
            var product = s.Product;
            var baseUnit = FindBaseUnit(unitsByProduct, s.ProductId);

            // F-07: التكلفة = متوسط مرجّح لدفعات المخزون المتبقية (بالوحدة الأساسية)، وإلا سعر تكلفة الوحدة الأساسية
            var cost = batchCosts.TryGetValue((s.ProductId, s.WarehouseId), out var weightedCost)
                ? weightedCost
                : RoundMoney(baseUnit?.CostPrice ?? 0m);

            return new StockReportDto(
                ProductId: s.ProductId,
                ProductName: product?.Name ?? "-",
                CategoryName: product?.ProductCategory?.Name ?? "غير مصنف",
                UnitName: string.IsNullOrWhiteSpace(baseUnit?.UnitName) ? "-" : baseUnit!.UnitName!,
                WarehouseName: s.Warehouse?.Name ?? "-",
                CurrentStock: s.Quantity,
                ReorderLevel: product?.ReorderLevel ?? 0m,
                PurchasePrice: cost,
                TotalValue: RoundMoney(s.Quantity * cost)
            );
        }).ToList();
    }

    public async Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync(int? warehouseId, CancellationToken ct)
    {
        var stocks = await _context.WarehouseStocks
            .AsNoTracking()
            .Include(s => s.Product)
                .ThenInclude(p => p!.ProductCategory)
            .Include(s => s.Warehouse)
            .Where(s => s.Quantity <= s.Product!.ReorderLevel && s.Product.ReorderLevel > 0 && (!warehouseId.HasValue || s.WarehouseId == warehouseId.Value))
            .ToListAsync(ct);

        if (stocks.Count == 0)
            return new List<LowStockReportDto>();

        var productIds = stocks.Select(s => s.ProductId).Distinct().ToList();
        var unitsByProduct = await GetProductUnitsAsync(productIds, ct);

        return stocks.Select(s =>
        {
            var product = s.Product!;
            var deficit = product.ReorderLevel - s.Quantity;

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
                ProductName: product.Name,
                CategoryName: product.ProductCategory?.Name ?? "غير مصنف",
                WarehouseName: s.Warehouse?.Name ?? "-",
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
        var query = _context.Customers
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

        return customers.Select(c =>
        {
            var totalSales = RoundMoney(salesByCustomer.TryGetValue(c.Id, out var sale) ? sale.TotalSales : 0m);
            var totalCredit = RoundMoney(salesByCustomer.TryGetValue(c.Id, out var credit) ? credit.TotalCredit : 0m);
            var totalReturns = RoundMoney(returnsByCustomer.TryGetValue(c.Id, out var ret) ? ret.TotalReturns : 0m);
            var totalPayments = RoundMoney(receiptsByCustomer.TryGetValue(c.Id, out var receipt) ? receipt.TotalPayments : 0m);

            // F-07: الرصيد الحالي = صافي الذمة (الآجل) − مرتجعات − سندات قبض
            // مطابقة لـ PartyBalanceCalculator في Business (لا يمكن لـDataAccess استدعاؤه):
            // Σ Posted SalesInvoices (NetTotal − PaidAmount) − Σ Posted SalesReturns net − Σ Posted CustomerReceipts.Amount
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
        var query = _context.Suppliers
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

        return suppliers.Select(s =>
        {
            var totalPurchases = RoundMoney(purchasesBySupplier.TryGetValue(s.Id, out var purchase) ? purchase.TotalPurchases : 0m);
            var unpaidPurchases = RoundMoney(purchasesBySupplier.TryGetValue(s.Id, out var unpaid) ? unpaid.UnpaidTotal : 0m);
            var totalReturns = RoundMoney(returnsBySupplier.TryGetValue(s.Id, out var ret) ? ret.TotalReturns : 0m);
            var totalPayments = RoundMoney(paymentsBySupplier.TryGetValue(s.Id, out var payment) ? payment.TotalPayments : 0m);
            var totalDebit = RoundMoney(totalReturns + totalPayments);

            // F-07: الرصيد الحالي = Σ(NetTotal − PaidAmount) − مرتجعات − مدفوعات (المستندات المرحّلة فقط)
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
                ProductId = tl.ProductUnit!.ProductId,
                WarehouseName = tl.InventoryTransaction.Warehouse!.Name,
                MovementType = tl.InventoryTransaction.MovementType,
                ReferenceType = tl.InventoryTransaction.ReferenceType,
                ReferenceId = tl.InventoryTransaction.ReferenceId,
                tl.Quantity
            })
            .ToListAsync(ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // F-23: الرصيد الجاري يُحسب على كل التاريخ تصاعدياً (لكل صنف) ثم يُرشَّح للعرض فقط
        // (كان يُحسب داخل الفلتر ثم يُعرض تنازلياً فتنقلب القيم) — العرض تنازلي بلا قلب للحساب
        var balancesByProduct = new Dictionary<int, decimal>();
        var rows = new List<(DateTime CreatedAt, ProductMovementReportDto Row)>(rawData.Count);

        foreach (var item in rawData)
        {
            var quantityChange = SignedQuantityChange(item.MovementType, item.Quantity);
            var runningBalance = balancesByProduct.GetValueOrDefault(item.ProductId, 0m) + quantityChange;
            balancesByProduct[item.ProductId] = runningBalance;

            if (fromDate.HasValue && item.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && item.CreatedAt >= toExclusive.Value) continue;

            rows.Add((item.CreatedAt, new ProductMovementReportDto(
                Date: item.CreatedAt,
                WarehouseName: item.WarehouseName,
                MovementType: item.MovementType.ToString(),
                ReferenceNo: $"{item.ReferenceType} #{item.ReferenceId}",
                QuantityChange: quantityChange,
                QuantityAfter: runningBalance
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

        var query = _context.WarehouseStocks
            .AsNoTracking()
            .Include(ws => ws.Product)
                .ThenInclude(p => p!.ProductCategory)
            .Include(ws => ws.Product)
                .ThenInclude(p => p!.Units)
            .Include(ws => ws.Warehouse)
            .AsQueryable();

        if (warehouseId.HasValue)
            query = query.Where(ws => ws.WarehouseId == warehouseId.Value);

        var stocks = await query
            .OrderBy(ws => ws.Warehouse!.Name)
            .ThenBy(ws => ws.Product!.Name)
            .ToListAsync(ct);

        if (stocks.Count == 0)
            return new List<StockBalanceReportDto>();

        var productIds = stocks.Select(ws => ws.ProductId).Distinct().ToList();
        var batchCosts = await GetWeightedBatchCostsAsync(productIds, ct);

        return stocks.Select(ws =>
        {
            var product = ws.Product;
            var baseUnitCost = product?.Units.FirstOrDefault(u => u.IsBaseUnit)?.CostPrice
                            ?? product?.Units.FirstOrDefault()?.CostPrice
                            ?? 0m;

            // F-07: التكلفة = متوسط مرجّح لدفعات المخزون المتبقية، وإلا سعر تكلفة الوحدة الأساسية
            var cost = batchCosts.TryGetValue((ws.ProductId, ws.WarehouseId), out var weightedCost)
                ? weightedCost
                : RoundMoney(baseUnitCost);

            return new StockBalanceReportDto(
                ProductId: ws.ProductId,
                ProductName: product?.Name ?? "-",
                CategoryName: product?.ProductCategory?.Name,
                WarehouseId: ws.WarehouseId,
                WarehouseName: ws.Warehouse?.Name ?? "-",
                CurrentStock: ws.Quantity,
                ReorderLevel: product?.ReorderLevel ?? 0m,
                Cost: cost,
                TotalValue: RoundMoney(ws.Quantity * cost)
            );
        }).ToList();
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
                ProductId = tl.ProductUnit!.ProductId,
                ProductName = tl.ProductUnit.Product.Name,
                WarehouseName = tl.InventoryTransaction.Warehouse!.Name,
                MovementType = tl.InventoryTransaction.MovementType,
                tl.Quantity,
                ReferenceType = tl.InventoryTransaction.ReferenceType,
                ReferenceId = tl.InventoryTransaction.ReferenceId,
                WarehouseId = tl.InventoryTransaction.WarehouseId
            })
            .ToListAsync(ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // F-21: الرصيد قبل/بعد يُحسب تصاعدياً على كل التاريخ (بما فيه ما قبل from كرصيد افتتاحي)،
        // ثم يُرشَّح نطاق العرض؛ والعرض تنازلياً بعده بلا قلب للقيم المحسوبة
        var balances = new Dictionary<(int ProductId, short WarehouseId), decimal>();
        var rows = new List<(DateTime CreatedAt, WarehouseMovementReportDto Row)>(items.Count);

        foreach (var im in items)
        {
            var key = (im.ProductId, im.WarehouseId);
            var before = balances.GetValueOrDefault(key, 0m);
            var change = SignedQuantityChange(im.MovementType, im.Quantity);
            var after = before + change;
            balances[key] = after;

            if (fromDate.HasValue && im.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && im.CreatedAt >= toExclusive.Value) continue;

            rows.Add((im.CreatedAt, new WarehouseMovementReportDto(
                Date: im.CreatedAt,
                ProductId: im.ProductId,
                ProductName: im.ProductName,
                WarehouseName: im.WarehouseName,
                MovementType: GetInventoryTransactionTypeArabic(im.MovementType),
                QuantityChange: change,
                QuantityBefore: before,
                QuantityAfter: after,
                ReferenceType: im.ReferenceType?.ToString(),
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
                MovementType = tl.InventoryTransaction.MovementType,
                tl.InventoryTransaction.ReferenceType,
                tl.InventoryTransaction.ReferenceId,
                ProductId = tl.ProductUnit!.ProductId,
                WarehouseId = tl.InventoryTransaction.WarehouseId,
                tl.Quantity,
                tl.UnitCost,
                tl.InventoryTransaction.CreatedByUserName
            })
            .ToListAsync(ct);

        var fromDate = from?.Date;
        var toExclusive = to.HasValue ? EndOfDayExclusive(to.Value) : (DateTime?)null;

        // Compute running balance per (ProductId, WarehouseId) — تصاعدياً على كل التاريخ
        var balances = new Dictionary<(int ProductId, short WarehouseId), decimal>();
        var ledger = new List<DetailedStockLedgerDto>(rawData.Count);

        foreach (var r in rawData)
        {
            var key = (r.ProductId, r.WarehouseId);
            var before = balances.GetValueOrDefault(key, 0m);
            var change = SignedQuantityChange(r.MovementType, r.Quantity);
            var after = before + change;
            balances[key] = after;

            if (fromDate.HasValue && r.CreatedAt < fromDate.Value) continue;
            if (toExclusive.HasValue && r.CreatedAt >= toExclusive.Value) continue;

            var refNo = r.TransactionNo.ToString();
            var refType = r.ReferenceType?.ToString() ?? r.MovementType.ToString();

            ledger.Add(new DetailedStockLedgerDto(
                r.CreatedAt,
                refNo,
                refType,
                GetInventoryTransactionTypeArabic(r.MovementType),
                before,
                change,
                after,
                r.UnitCost,
                r.Quantity * r.UnitCost,
                r.CreatedByUserName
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
            var salesQuery = _context.SalesReturnLines
                .Include(srl => srl.SalesReturn)
                    .ThenInclude(sr => sr!.Customer)
                .Include(srl => srl.SalesInvoiceLine)
                    .ThenInclude(sil => sil.Product)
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
                .Select(srl => new ReturnsReportDto(
                    srl.SalesReturn!.ReturnNo.ToString(),
                    srl.SalesReturn.ReturnDate,
                    "مبيعات",
                    srl.SalesReturn.Customer != null ? srl.SalesReturn.Customer.Name : null,
                    srl.SalesInvoiceLine!.Product!.Name,
                    srl.Quantity,
                    srl.Amount,
                    null,
                    srl.SalesReturn.Status == InvoiceStatus.Posted ? "مرحل" : "مسودة"
                ))
                .ToListAsync(ct);

            result.AddRange(salesData);
        }

        // Purchase returns (unless filtering to Sales only)
        if (string.IsNullOrEmpty(returnType) || returnType == "Purchases")
        {
            var purchaseQuery = _context.PurchaseReturnLines
                .Include(prl => prl.PurchaseReturn)
                    .ThenInclude(pr => pr!.Supplier)
                .Include(prl => prl.PurchaseInvoiceLine)
                    .ThenInclude(pil => pil.Product)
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
                .Select(prl => new ReturnsReportDto(
                    prl.PurchaseReturn!.ReturnNo.ToString(),
                    prl.PurchaseReturn.ReturnDate.ToDateTime(TimeOnly.MinValue),
                    "مشتريات",
                    prl.PurchaseReturn.Supplier.Name,
                    prl.PurchaseInvoiceLine!.Product!.Name,
                    prl.Quantity,
                    prl.Amount,
                    null,
                    prl.PurchaseReturn.Status == InvoiceStatus.Posted ? "مرحل" : "مسودة"
                ))
                .ToListAsync(ct);

            result.AddRange(purchaseData);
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

        var units = await _context.ProductUnits
            .AsNoTracking()
            .Where(pu => productIds.Contains(pu.ProductId))
            .Select(pu => new ProductUnitInfo(
                pu.ProductId,
                pu.Factor,
                pu.IsBaseUnit,
                pu.CostPrice,
                pu.Unit.Name))
            .ToListAsync(ct);

        return units
            .GroupBy(u => u.ProductId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private static ProductUnitInfo? FindBaseUnit(
        Dictionary<int, List<ProductUnitInfo>> unitsByProduct, int productId)
    {
        if (!unitsByProduct.TryGetValue(productId, out var units) || units.Count == 0)
            return null;

        return units.FirstOrDefault(u => u.IsBaseUnit) ?? units[0];
    }

    /// <summary>
    /// متوسط تكلفة الوحدة الأساسية المرجّح حتى الكمية المتبقية من دفعات المخزون لكل (صنف، مستودع) — F-07.
    /// </summary>
    private async Task<Dictionary<(int ProductId, short WarehouseId), decimal>> GetWeightedBatchCostsAsync(
        List<int>? productIds, CancellationToken ct)
    {
        if (productIds is { Count: 0 })
            return new Dictionary<(int ProductId, short WarehouseId), decimal>();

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
                r => RoundMoney(r.Value / r.Quantity));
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

        var lowStockCount = await _context.WarehouseStocks
            .CountAsync(s => s.Quantity <= s.Product!.ReorderLevel && s.Product.ReorderLevel > 0, ct);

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
        var totalReceivables = RoundMoney(receivablesSales - receivablesReturns - receivablesReceipts);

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
        var totalPayables = RoundMoney(payablesPurchases - payablesReturns - payablesPayments);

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
