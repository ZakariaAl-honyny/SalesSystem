using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;
    private readonly IReportRepository _reportRepository;
    private readonly ILogger<ReportService> _logger;

    public ReportService(IUnitOfWork uow, IReportRepository reportRepository, ILogger<ReportService> logger)
    {
        _uow = uow;
        _reportRepository = reportRepository;
        _logger = logger;
    }

    public Result<IEnumerable<SalesReportDto>> GetSalesReport(int? warehouseId, DateTime from, DateTime to)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
            {
                _logger.LogWarning("Sales report failed: Start date {From} is after end date {To}", from, to);
                return Result<IEnumerable<SalesReportDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
            }

            _logger.LogInformation("Generating sales report from {From} to {To} for warehouse {WarehouseId}", from, to, warehouseId);
            var report = _reportRepository.GetSalesReport(warehouseId, from, to);
            return Result<IEnumerable<SalesReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales report");
            return Result<IEnumerable<SalesReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المبيعات");
        }
    }

    public Result<IEnumerable<PurchaseReportDto>> GetPurchasesReport(int? warehouseId, DateTime from, DateTime to)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<IEnumerable<PurchaseReportDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Generating purchases report from {From} to {To} for warehouse {WarehouseId}", from, to, warehouseId);
            var report = _reportRepository.GetPurchasesReport(warehouseId, from, to);
            return Result<IEnumerable<PurchaseReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating purchases report");
            return Result<IEnumerable<PurchaseReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المشتريات");
        }
    }

    public Result<IEnumerable<StockReportDto>> GetStockReport(int? warehouseId)
    {
        try
        {
            _logger.LogInformation("Generating stock report for warehouse: {WarehouseId}", warehouseId ?? 0);
            var report = _reportRepository.GetStockReport(warehouseId);
            return Result<IEnumerable<StockReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating stock report");
            return Result<IEnumerable<StockReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المخزون");
        }
    }

    public Result<IEnumerable<CustomerFinancialBalanceDto>> GetCustomerBalancesReport(int? customerId)
    {
        try
        {
            _logger.LogInformation("Generating customer balances report for customer: {CustomerId}", customerId ?? 0);
            var report = _reportRepository.GetCustomerBalancesReport(customerId);
            return Result<IEnumerable<CustomerFinancialBalanceDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating customer balances report");
            return Result<IEnumerable<CustomerFinancialBalanceDto>>.Failure("حدث خطأ أثناء إنشاء تقرير أرصدة العملاء");
        }
    }

    public Result<IEnumerable<SupplierBalanceReportDto>> GetSupplierBalancesReport(int? supplierId)
    {
        try
        {
            _logger.LogInformation("Generating supplier balances report for supplier: {SupplierId}", supplierId ?? 0);
            var report = _reportRepository.GetSupplierBalancesReport(supplierId);
            return Result<IEnumerable<SupplierBalanceReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating supplier balances report");
            return Result<IEnumerable<SupplierBalanceReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير أرصدة الموردين");
        }
    }

    public Result<IEnumerable<ProductMovementReportDto>> GetProductMovementsReport(int? productId, DateTime? from, DateTime? to)
    {
        try
        {
            // F-15: null = كل الأصناف (الـRepository يدعمه) — ورفض القيمة غير الصالحة صريح
            if (productId.HasValue && productId.Value <= 0)
                return Result<IEnumerable<ProductMovementReportDto>>.Failure("معرف المنتج غير صالح");

            _logger.LogInformation("Generating product movements report for product: {ProductId}", productId);
            var report = _reportRepository.GetProductMovementsReport(productId, from, to);
            return Result<IEnumerable<ProductMovementReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating product movements report");
            return Result<IEnumerable<ProductMovementReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير حركات المنتج");
        }
    }

    public Result<IEnumerable<LowStockReportDto>> GetLowStockReport(int? warehouseId)
    {
        try
        {
            _logger.LogInformation("Generating low stock report for warehouse: {WarehouseId}", warehouseId);
            var report = _reportRepository.GetLowStockReport(warehouseId);
            return Result<IEnumerable<LowStockReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating low stock report");
            return Result<IEnumerable<LowStockReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المخزون المنخفض");
        }
    }

    public Result<DashboardSummaryDto> GetDashboardSummary()
    {
        try
        {
            _logger.LogInformation("Generating dashboard summary");
            var summary = _reportRepository.GetDashboardSummary();
            return Result<DashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating dashboard summary");
            return Result<DashboardSummaryDto>.Failure("حدث خطأ أثناء إنشاء ملخص لوحة التحكم");
        }
    }

    public Result<List<StockBalanceReportDto>> GetStockBalanceReport(int? warehouseId)
    {
        try
        {
            _logger.LogInformation("Generating stock balance report for warehouse: {WarehouseId}", warehouseId);
            var report = _reportRepository.GetStockBalanceReport(warehouseId);
            return Result<List<StockBalanceReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating stock balance report");
            return Result<List<StockBalanceReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير أرصدة المخزون");
        }
    }

    public Result<List<WarehouseMovementReportDto>> GetWarehouseMovements(int? warehouseId, DateTime? from, DateTime? to)
    {
        try
        {
            _logger.LogInformation("Generating warehouse movements report for warehouse: {WarehouseId} from {From} to {To}", warehouseId, from, to);
            var report = _reportRepository.GetWarehouseMovements(warehouseId, from, to);
            return Result<List<WarehouseMovementReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating warehouse movements report");
            return Result<List<WarehouseMovementReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير حركات المستودع");
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // Detailed Stock Ledger
    // ─────────────────────────────────────────────────────────────────────
    public Result<List<DetailedStockLedgerDto>> GetDetailedStockLedger(
        int? productId, int? warehouseId, DateTime? from, DateTime? to)
    {
        try
        {
            _logger.LogInformation("Generating detailed stock ledger — productId: {ProductId}, warehouseId: {WhId}, from: {From}, to: {To}",
                productId, warehouseId, from, to);
            var report = _reportRepository.GetDetailedStockLedger(productId, warehouseId, from, to);
            return Result<List<DetailedStockLedgerDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating detailed stock ledger");
            return Result<List<DetailedStockLedgerDto>>.Failure("حدث خطأ أثناء إنشاء كشف حركة الأصناف");
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // Returns Report
    // ─────────────────────────────────────────────────────────────────────
    public Result<List<ReturnsReportDto>> GetReturnsReport(
        string? returnType, DateTime? from, DateTime? to, int? productId)
    {
        try
        {
            _logger.LogInformation("Generating returns report — returnType: {Type}, from: {From}, to: {To}, productId: {ProductId}",
                returnType, from, to, productId);
            var report = _reportRepository.GetReturnsReport(returnType, from, to, productId);
            return Result<List<ReturnsReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating returns report");
            return Result<List<ReturnsReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المرتجعات");
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // Aging Report
    // ─────────────────────────────────────────────────────────────────────
    public Result<List<AgingReportDto>> GetAgingReport(
        string partyType, int? partyId)
    {
        try
        {
            _logger.LogInformation("Generating aging report — partyType: {Type}, partyId: {Id}", partyType, partyId);

            // G8-F2 (Minor): نوع طرف غير معروف = رفض عربي صريح لا نجاح فارغ — القيم المعروفة تبقى كما هي.
            if (!string.Equals(partyType, "Customers", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(partyType, "Suppliers", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Aging report called with unknown partyType: {Type}", partyType);
                return Result<List<AgingReportDto>>.Failure(
                    "نوع الطرف غير معروف — القيم المقبولة: العملاء (Customers) أو الموردون (Suppliers)");
            }

            // Major #2 (TASK-061): تقادم موحّد من PartyBalanceCalculator بمعادلة الرصيد نفسها (FIFO للسندات/المرتجعات/الدفعات)
            var report = PartyBalanceCalculator.BuildAgingReport(_uow, partyType, partyId);
            return Result<List<AgingReportDto>>.Success(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating aging report");
            return Result<List<AgingReportDto>>.Failure("حدث خطأ أثناء إنشاء تقرير أعمار الديون");
        }
    }

    public Result<IEnumerable<ExpiredProductDto>> GetExpiredProductsReport(int thresholdDays)
    {
        try
        {
            if (thresholdDays < 0)
            {
                _logger.LogWarning("Expired products report called with negative threshold: {ThresholdDays}", thresholdDays);
                return Result<IEnumerable<ExpiredProductDto>>.Failure("عدد الأيام يجب أن يكون صفراً أو أكثر");
            }

            var cutoffDate = DateOnly.FromDateTime(DateTime.Today.AddDays(thresholdDays));

            _logger.LogInformation("Generating expired products report with threshold {ThresholdDays} days (cutoff: {CutoffDate})",
                thresholdDays, cutoffDate);

            // Phase 25: ExpirationDate moved from Product to InventoryBatch.ExpiryDate
            // F-33: الدفعات المستهلكة (QuantityRemaining = 0) لا تُعدّ منتهية — الشرط QuantityRemaining > 0
            // G7-F3 (قرار المالك 2026-12-28 — «سطر لكل دفعة منتهية بمستودعها»): سطر لكل دفعة (لا تجميع بالصنف).
            var batches = _uow.InventoryBatches.ToList(
                b => b.ExpiryDate.HasValue && b.ExpiryDate.Value <= cutoffDate && b.QuantityRemaining > 0,
                null, false);

            if (batches.Count == 0)
            {
                _logger.LogInformation("Found 0 expired/expiring batches within {ThresholdDays} days", thresholdDays);
                return Result<IEnumerable<ExpiredProductDto>>.Success(new List<ExpiredProductDto>());
            }

            batches = batches
                .OrderBy(b => b.ExpiryDate)
                .ThenBy(b => b.Id)
                .ToList();

            var distinctProductIds = batches.Select(b => b.ProductId).Distinct().ToList();
            var distinctWarehouseIds = batches.Select(b => b.WarehouseId).Distinct().ToList();

            // G7-F3 (RULE-N251): الأصناف/التصنيفات/المستودعات بـignoreQueryFilters: true
            // حتى لا يسقط صنف أو مستودع معطّل من التقرير صامتاً.
            var products = _uow.Products.ToList(
                p => distinctProductIds.Contains(p.Id),
                null, true);

            var productsById = products.ToDictionary(p => p.Id);

            var categoryIds = products.Select(p => p.CategoryId).Distinct().ToList();
            var categoryNames = categoryIds.Count == 0
                ? new Dictionary<int, string>()
                : (_uow.ProductCategories.ToList(
                        c => categoryIds.Contains(c.Id),
                        null, true))
                    .ToDictionary(c => c.Id, c => c.Name);

            var warehouseNames = distinctWarehouseIds.Count == 0
                ? new Dictionary<short, string>()
                : (_uow.Warehouses.ToList(
                        w => distinctWarehouseIds.Contains(w.Id),
                        null, true))
                    .ToDictionary(w => w.Id, w => w.Name);

            var today = DateTime.Today;
            var dtos = batches.Select(b =>
            {
                productsById.TryGetValue(b.ProductId, out var product);
                var expiryDateTime = b.ExpiryDate!.Value.ToDateTime(TimeOnly.MinValue);
                warehouseNames.TryGetValue(b.WarehouseId, out var warehouseName);
                var categoryName = product != null
                                   && categoryNames.TryGetValue(product.CategoryId, out var foundCategory)
                    ? foundCategory
                    : null;

                return new ExpiredProductDto(
                    ProductId: b.ProductId,
                    ProductName: string.IsNullOrWhiteSpace(product?.Name) ? "غير معروف" : product!.Name,
                    CategoryName: categoryName,
                    WarehouseName: string.IsNullOrWhiteSpace(warehouseName) ? "غير معروف" : warehouseName,
                    CurrentStock: b.QuantityRemaining, // كمية الدفعة المتبقية (لا مجموع رصيد الصنف)
                    ExpirationDate: expiryDateTime,
                    // موجب = منتهي منذ N يوماً · 0 = ينتهي اليوم · سالب = لم ينتهِ بعد (ينتهي خلال |N| يوماً)
                    DaysExpired: (today - expiryDateTime).Days,
                    WarehouseId: b.WarehouseId,
                    BatchId: b.Id
                );
            }).ToList();

            _logger.LogInformation("Found {Count} expired/expiring products within {ThresholdDays} days", dtos.Count, thresholdDays);

            return Result<IEnumerable<ExpiredProductDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating expired products report");
            return Result<IEnumerable<ExpiredProductDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المنتجات المنتهية");
        }
    }
}
