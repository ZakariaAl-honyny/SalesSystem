using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

public interface IReportService
{
    /// <summary>
    /// Get sales report for a date range (Posted invoices only)
    /// </summary>
    Result<IEnumerable<SalesReportDto>> GetSalesReport(int? warehouseId, DateTime from, DateTime to);

    /// Get purchases report for a date range (Posted invoices only)
    Result<IEnumerable<PurchaseReportDto>> GetPurchasesReport(int? warehouseId, DateTime from, DateTime to);
    /// Get stock report for a specific warehouse or all warehouses
    Result<IEnumerable<StockReportDto>> GetStockReport(int? warehouseId);
    /// Get customer balances report
    Result<IEnumerable<CustomerFinancialBalanceDto>> GetCustomerBalancesReport(int? customerId);
    /// Get supplier balances report
    Result<IEnumerable<SupplierBalanceReportDto>> GetSupplierBalancesReport(int? supplierId);
    /// Get product movements report for a specific product
    Result<IEnumerable<ProductMovementReportDto>> GetProductMovementsReport(int? productId, DateTime? from, DateTime? to);
    /// Get low stock products (below reorder level)
    Result<IEnumerable<LowStockReportDto>> GetLowStockReport(int? warehouseId);
    /// Get dashboard summary statistics
    Result<DashboardSummaryDto> GetDashboardSummary();

    /// <summary>
    /// Get expired products report with optional threshold (0 = already expired)
    /// </summary>
    Result<IEnumerable<ExpiredProductDto>> GetExpiredProductsReport(int thresholdDays);

    /// <summary>
    /// Get stock balance report — shows current stock, reorder level, average cost, and total value per product/warehouse
    /// </summary>
    Result<List<StockBalanceReportDto>> GetStockBalanceReport(int? warehouseId);

    /// <summary>
    /// Get warehouse movement report — shows inventory movements with quantities before/after
    /// </summary>
    Result<List<WarehouseMovementReportDto>> GetWarehouseMovements(int? warehouseId, DateTime? from, DateTime? to);

    // ─── Detailed Stock Ledger ──────────────────────────────────────────
    /// <summary>
    /// Get detailed stock ledger — full audit trail of inventory movements with running balances.
    /// </summary>
    Result<List<DetailedStockLedgerDto>> GetDetailedStockLedger(int? productId, int? warehouseId, DateTime? from, DateTime? to);

    // ─── Returns Report ─────────────────────────────────────────────────
    /// <summary>
    /// Get combined sales/purchase returns report.
    /// </summary>
    Result<List<ReturnsReportDto>> GetReturnsReport(string? returnType, DateTime? from, DateTime? to, int? productId);

    // ─── Aging Report ───────────────────────────────────────────────────
    /// <summary>
    /// Get customer/supplier aging report — balance aging buckets.
    /// </summary>
    Result<List<AgingReportDto>> GetAgingReport(string partyType, int? partyId);
}
