namespace SalesSystem.Common.Helpers;

/// <summary>
/// RULE-N169/N172 — البيت الواحد لكمية الحركة الفعّالة في تسوية المخزون (TASK-053):
/// «المتوقع» رصيد مسجَّل قبل التسوية و«الفعلي» بعد الجرد ⇒ الحركة = الفعلي − المتوقع بإشارتها.
/// يستهلكه BLL والـMock معاً — ممنوع نسخ المعادلة في أي ملف آخر.
/// </summary>
public static class InventoryAdjustmentQuantity
{
    /// <summary>صافي الحركة الموقّعة: موجب = زيادة، سالب = نقص، صفر = لا حركة.</summary>
    public static decimal SignedDelta(decimal expectedQuantity, decimal actualQuantity)
        => actualQuantity - expectedQuantity;
}
