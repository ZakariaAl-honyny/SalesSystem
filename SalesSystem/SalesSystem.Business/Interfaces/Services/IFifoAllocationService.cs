using SalesSystem.DTO.Common;
using SalesSystem.Models;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for FIFO (First In First Out) and FEFO (First Expiry First Out)
/// inventory batch allocation during stock-out operations.
/// </summary>
public interface IFifoAllocationService
{
    /// <summary>
    /// Adds purchase batches when stock is received.
    /// Creates one or more InventoryBatch records that are tracked by EF Core
    /// but NOT saved — the caller is responsible for SaveChanges within their transaction.
    /// </summary>
    Result<List<InventoryBatch>> AddPurchaseBatches(
        int productId,
        short warehouseId,
        decimal quantity,
        decimal unitCost,
        DateOnly? expiryDate,
        int? purchaseInvoiceId,
        bool isOpeningBatch,
        int? purchaseInvoiceLineId = null,
        int? inventoryAdjustmentLineId = null,
        int? salesReturnLineId = null);

    /// <summary>
    /// Deducts quantity from the earliest batches using FIFO (or FEFO if any batch has an ExpiryDate).
    /// Returns the list of allocations created with their unit costs.
    /// Modifies InventoryBatch entities in the change tracker — caller must save.
    /// </summary>
    Result<List<InventoryBatchAllocation>> DeductFromBatches(
        int productId,
        short warehouseId,
        decimal quantityNeeded,
        int? SalesInvoiceLineId,
        int? createdByUserId);

    /// <summary>
    /// Returns quantity back to the original batch (for sales returns).
    /// Creates a new return InventoryBatch since allocations are consumed.
    /// The new batch is tracked by EF Core but NOT saved — caller must save.
    /// </summary>
    Result ReturnToBatch(
        int batchId,
        decimal quantityReturned,
        int? salesReturnLineId,
        int? createdByUserId);

    /// <summary>
    /// Gets the current stock breakdown by batch for a product+warehouse.
    /// Returns all active (non-zero quantity) batches sorted by FIFO/FEFO order.
    /// </summary>
    Result<List<BatchStockInfo>> GetBatchBreakdown(
        int productId, short warehouseId);

    /// <summary>
    /// Gets the current weighted average cost from all active batches with remaining quantity.
    /// Returns 0 if no stock exists.
    /// </summary>
    Result<decimal> GetCurrentStockCost(
        int productId, short warehouseId);
}

/// <summary>
/// Tracks allocation from a specific batch to a sales invoice line.
/// Used as a return DTO — no dedicated entity exists.
/// </summary>
public record InventoryBatchAllocation(
    int BatchId,
    decimal Quantity,
    decimal UnitCost,
    int? SalesInvoiceLineId = null
);

/// <summary>
/// Snapshot of a single batch's current stock state for display/reporting.
/// </summary>
public record BatchStockInfo(
    int BatchId,
    decimal RemainingQuantity,
    decimal OriginalQuantity,
    decimal UnitCost,
    DateTime? ExpiryDate,
    DateTime ReceivedDate,
    bool IsExpired
);
