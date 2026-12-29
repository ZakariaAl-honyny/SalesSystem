using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Inventory management service.
/// Handles stock levels, inventory transactions, and warehouse transfers.
/// </summary>
public interface IInventoryService
{
    // ─── Stock Level Operations ────────────────────────
    Result<decimal> GetStock(int productId, int warehouseId);
    Result IncreaseStock(int productId, int warehouseId, decimal quantity, decimal? unitCost = null, int? userId = null);
    Result DecreaseStock(int productId, int warehouseId, decimal quantity, decimal? unitCost = null, int? userId = null);
    Result ValidateStock(int productId, int warehouseId, decimal requiredQty, bool allowNegativeStock = false);

    // ─── Warehouse Stock Query ────────────────────────
    Result<IEnumerable<WarehouseStockDto>> GetWarehouseStock(int warehouseId, string? search);
    Result<PagedResult<WarehouseStockDto>> GetWarehouseStocks(int? warehouseId, int? productId, int page, int pageSize);

    // ─── Inventory Transaction ────────────────────────
    Result<InventoryTransactionDto> CreateTransaction(CreateInventoryTransactionRequest request, int userId);
    Result<InventoryTransactionDto> PostTransaction(int transactionId, int userId);
    Result<InventoryTransactionDto> CancelTransaction(int transactionId, int userId);
    Result<InventoryTransactionDto> GetTransactionById(int id);
    Result<PagedResult<InventoryTransactionDto>> GetAllTransactions(int? warehouseId, int? transactionType, int page, int pageSize);

    // ─── Movement History ────────────────────────────
    Result<PagedResult<InventoryTransactionDto>> GetMovements(int? productId, int? warehouseId, int? transactionType, DateTime? from, DateTime? to, int page, int pageSize);
}
