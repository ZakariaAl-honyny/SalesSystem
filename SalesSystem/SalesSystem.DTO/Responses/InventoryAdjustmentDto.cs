namespace SalesSystem.DTO.Responses;

public record InventoryAdjustmentDto(
    int Id,
    string AdjustmentNo,
    short WarehouseId,
    string? WarehouseName,
    byte AdjustmentType,
    string? AdjustmentTypeName,
    string? Reason,
    byte Status,
    string? StatusName,
    DateTime CreatedAt,
    string? CreatedByUserName,
    DateTime? PostedAt,
    DateTime? CancelledAt,
    List<InventoryAdjustmentLineDto>? Lines
);

/// <summary>
/// سطر تسوية مخزون — <paramref name="ExpiryDate"/> تاريخ انتهاء الدفعة الناتجة عن السطر (`RULE-N217`،
/// <c>date NULL</c>؛ <c>null</c> لصنف لا ينتهي أو لمسار خصم) · <paramref name="ProductId"/> معرّف الصنف
/// من قاعدة البيانات (<c>ProductUnit.ProductId</c>) — يُعرض «رقم الصنف» في شبكة السطور (`RULE-N254`).
/// </summary>
public record InventoryAdjustmentLineDto(
    int Id,
    int InventoryAdjustmentId,
    int ProductUnitId,
    string? ProductUnitName,
    decimal ExpectedQuantity,
    decimal ActualQuantity,
    decimal UnitCost,
    DateTime? ExpiryDate = null,
    int ProductId = 0
);
