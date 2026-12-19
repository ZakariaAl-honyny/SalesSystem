namespace SalesSystem.Common.Enums;

/// <summary>
/// أنواع تسوية المخزون حسب schema: 1=Addition, 2=Deduction, 3=Correction, 4=Opening.
/// </summary>
public enum InventoryAdjustmentType : byte
{
    Addition = 1,
    Deduction = 2,
    Correction = 3,
    Opening = 4      // بضاعة أول المدة
}
