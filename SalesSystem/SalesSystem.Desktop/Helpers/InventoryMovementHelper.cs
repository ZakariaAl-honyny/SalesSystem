namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// اتجاه حركة المخزون المشتق من نوع الحركة (AGENTS.md §3 — <c>InventoryTransactionType</c>).
/// <para>
/// بيت واحد لتصنيف الاتجاه (RULE-N169…N172): لا يُشتق من إشارة مجموع كميات السطور لأن
/// السطور قد تكون بوحدات مختلفة فلا تُجمع (M9)، ولا من إشارة الكمية إطلاقاً — فكمية سطر
/// الجرد/التسوية في الوضع الحقيقي مطلقة دائماً (<c>InventoryAdjustmentService</c> يكتب
/// <c>Math.Abs(delta)</c> في الترحيل والإلغاء، و<c>InventoryTransactionLine</c> يرفض ≤ 0،
/// وDTO القائمة يمرّر الكمية خاماً بلا إشارة) ⇒ لا يمكن اشتقاق الاتجاه منها (RULE-N196).
/// </para>
/// <list type="bullet">
/// <item>وارد: 1 مشتريات · 4 مرتجع مبيعات · 6 تحويل داخل · 10 رصيد افتتاحي · 12 استلام داخلي.</item>
/// <item>صادر: 2 مرتجع مشتريات · 3 مبيعات · 5 تحويل خارج · 9 تلف · 11 صرف داخلي.</item>
/// <item>محايد: 7 جرد · 8 تسوية — دائماً.</item>
/// </list>
/// </summary>
public enum InventoryMovementDirection
{
    Neutral = 0,
    Incoming = 1,
    Outgoing = 2,
}

/// <summary>مصنّف اتجاه حركة المخزون — يستهلكه شريط التصفية والملخص وعرض الكمية في شاشة حركات المخزون.</summary>
public static class InventoryMovementHelper
{
    /// <summary>
    /// الاتجاه الثابت من نوع الحركة وحده: 7 جرد و8 تسوية = <see cref="InventoryMovementDirection.Neutral"/>
    /// دائماً (كمية سطر الجرد/التسوية مطلقة في الوضع الحقيقي ⇒ لا إشارة في DTO القائمة).
    /// </summary>
    public static InventoryMovementDirection DirectionOf(byte movementType) => movementType switch
    {
        1 or 4 or 6 or 10 or 12 => InventoryMovementDirection.Incoming,
        2 or 3 or 5 or 9 or 11 => InventoryMovementDirection.Outgoing,
        _ => InventoryMovementDirection.Neutral,
    };
}
