namespace SalesSystem.DTO.Requests;

public record CreateInventoryAdjustmentRequest(
    short WarehouseId,
    byte AdjustmentType,
    string? Reason = null,
    int? AdjustmentNo = null
);

/// <summary>
/// بند تسوية/رصيد افتتاحي — <paramref name="ExpiryDate"/> تاريخ انتهاء الدفعة الناتجة (`RULE-N217`):
/// إلزامي فقط عندما <c>Product.TrackExpiry = true</c>، ويُتجاهل في مسارات الخصم.
/// </summary>
public record AddInventoryAdjustmentLineRequest(
    int InventoryAdjustmentId,
    int ProductUnitId,
    decimal ExpectedQuantity,
    decimal ActualQuantity,
    decimal UnitCost,
    DateTime? ExpiryDate = null
);
