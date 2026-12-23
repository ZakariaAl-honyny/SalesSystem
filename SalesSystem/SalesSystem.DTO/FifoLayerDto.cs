namespace SalesSystem.DTO;

/// <summary>
/// Represents a FIFO inventory layer consumed for cost allocation.
/// Each layer corresponds to a portion of an InventoryBatch.
/// </summary>
public record FifoLayerDto(
    int BatchId,
    decimal QuantityConsumed,
    decimal UnitCost,
    decimal TotalCost  // computed: QuantityConsumed * UnitCost
);
