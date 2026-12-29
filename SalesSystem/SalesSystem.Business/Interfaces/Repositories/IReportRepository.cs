using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Repositories;

public interface IReportRepository
{
    // Sales Reports
    IEnumerable<SalesReportDto> GetSalesReport(int? warehouseId, DateTime from, DateTime to);

    // Purchase Reports
    IEnumerable<PurchaseReportDto> GetPurchasesReport(int? warehouseId, DateTime from, DateTime to);
    // Stock Reports
    IEnumerable<StockReportDto> GetStockReport(int? warehouseId);
    IEnumerable<LowStockReportDto> GetLowStockReport(int? warehouseId);
    // Customer Balances
    IEnumerable<CustomerFinancialBalanceDto> GetCustomerBalancesReport(int? customerId);
    // Supplier Balances
    IEnumerable<SupplierBalanceReportDto> GetSupplierBalancesReport(int? supplierId);
    // Product Movements
    IEnumerable<ProductMovementReportDto> GetProductMovementsReport(int? productId, DateTime? from, DateTime? to);
    // Stock Balance Report (v4.6.9+ Phase 26)
    List<StockBalanceReportDto> GetStockBalanceReport(int? warehouseId);
    // Warehouse Movement Report (v4.6.9+ Phase 26)
    List<WarehouseMovementReportDto> GetWarehouseMovements(int? warehouseId, DateTime? from, DateTime? to);
    // Dashboard Summary
    DashboardSummaryDto GetDashboardSummary();

    // ─── Detailed Stock Ledger ──────────────────────────────────────────
    /// <summary>
    /// Detailed stock ledger — full audit trail of inventory movements with running balances.
    /// </summary>
    List<DetailedStockLedgerDto> GetDetailedStockLedger(int? productId, int? warehouseId, DateTime? from, DateTime? to);

    // ─── Returns Report ─────────────────────────────────────────────────
    /// <summary>
    /// Combined sales/purchase returns report.
    /// </summary>
    List<ReturnsReportDto> GetReturnsReport(string? returnType, DateTime? from, DateTime? to, int? productId);
}
