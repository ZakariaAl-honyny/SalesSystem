using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IReportDesktopService
{
    Result<IReadOnlyList<SalesReportDto>> GetSales(DateTime? from = null, DateTime? to = null, int? customerId = null);
    Result<IReadOnlyList<PurchaseReportDto>> GetPurchases(DateTime? from = null, DateTime? to = null, int? supplierId = null);
    Result<IReadOnlyList<StockReportDto>> GetStockReport(int? warehouseId = null);
    Result<IReadOnlyList<CustomerBalanceReportDto>> GetCustomerBalances(int? customerId = null);
    Result<IReadOnlyList<SupplierBalanceReportDto>> GetSupplierBalances(int? supplierId = null);
    Result<IReadOnlyList<ProductMovementReportDto>> GetMovements(int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null);
    Result<IReadOnlyList<LowStockReportDto>> GetLowStock(int? warehouseId = null);
    Result<IReadOnlyList<ExpiredProductDto>> GetExpiredProducts(int thresholdDays = 0);
    Result<IReadOnlyList<StockBalanceReportDto>> GetStockBalance(int? warehouseId = null);
    Result<IReadOnlyList<WarehouseMovementReportDto>> GetWarehouseMovements(int? warehouseId = null, DateTime? from = null, DateTime? to = null);
    Result<IReadOnlyList<DetailedStockLedgerDto>> GetDetailedStockLedger(int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null);
    Result<IReadOnlyList<ReturnsReportDto>> GetReturnsReport(string? returnType = null, DateTime? from = null, DateTime? to = null, int? productId = null);
    Result<IReadOnlyList<AgingReportDto>> GetAgingReport(string partyType = "Customers", int? partyId = null);
}
