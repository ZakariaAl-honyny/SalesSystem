using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IInventoryDesktopService
{
    // Stock
    Result<IReadOnlyList<WarehouseStockDto>> GetStockByWarehouse(int warehouseId);
    Result<IReadOnlyList<WarehouseStockDto>> GetStockByProduct(int productId);

    // Transactions
    Result<IReadOnlyList<InventoryTransactionDto>> GetMovements(int? productId = null, int? warehouseId = null, int? movementType = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 50);
    Result<InventoryTransactionDto> CreateInventoryTransaction(CreateInventoryTransactionRequest request);
    Result<InventoryTransactionDto> PostInventoryTransaction(int id);
    Result<InventoryTransactionDto> CancelInventoryTransaction(int id);
    Result<InventoryTransactionDto> GetInventoryTransactionById(int id);
}
