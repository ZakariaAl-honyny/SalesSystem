namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لرسائل المخزن المشتركة بين شاشات النظام (<c>RULE-N169</c>…<c>RULE-N172</c>):
/// لا يُكرَّر نص التحذير داخل أي شاشة، وتُستهلك النصوص من هنا فقط.
/// </summary>
public static class WarehouseMessageHelper
{
    /// <summary>
    /// نص التحذير الواحد حين لا يكون هناك مخزن محدد — يُستخدم في الحارس الثاني
    /// <c>DefaultSelectionHelper.EnsureWarehouseSelected</c> الذي يمنع فتح منتقي الأصناف
    /// بلا مخزن، وفي الرسالة الإرشادية الداخلية لشاشة المنتقي.
    /// </summary>
    public const string SelectWarehouseFirstMessage =
        "لم تقم بتحديد المخزن. يرجى تحديد المخزن أولاً لعرض الكميات المتاحة";
}
