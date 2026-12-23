namespace SalesSystem.DTO.Requests;

/// <summary>
/// Request to create a new inventory batch.
/// Schema: date ExpiryDate (nullable),
/// decimal(18,3) QuantityReceived, decimal(18,3) QuantityRemaining (set to QuantityReceived),
/// decimal(18,2) UnitCost, int? PurchaseInvoiceId, int? PurchaseInvoiceLineId.
/// </summary>
public record CreateInventoryBatchRequest(
    int ProductId,
    short WarehouseId,
    decimal QuantityReceived,
    decimal UnitCost,
    int? PurchaseInvoiceId = null,
    int? PurchaseInvoiceLineId = null,
    DateOnly? ExpiryDate = null);
