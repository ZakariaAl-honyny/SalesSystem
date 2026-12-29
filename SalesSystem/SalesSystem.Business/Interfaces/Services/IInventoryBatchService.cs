using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for managing inventory batches (FIFO/FEFO tracking).
/// </summary>
public interface IInventoryBatchService
{
    /// <summary>
    /// Gets all active batches for a product, optionally filtered by warehouse.
    /// </summary>
    Result<List<InventoryBatchDto>> GetByProduct(int productId, int? warehouseId);

    /// <summary>
    /// Gets a single inventory batch by ID.
    /// </summary>
    Result<InventoryBatchDto> GetById(int id);

    /// <summary>
    /// Creates a new inventory batch (opening stock or manual entry).
    /// </summary>
    Result<InventoryBatchDto> Create(CreateInventoryBatchRequest request, int userId);

    /// <summary>
    /// Soft-deletes (deactivates) an inventory batch.
    /// </summary>
    Result Deactivate(int id);
}
