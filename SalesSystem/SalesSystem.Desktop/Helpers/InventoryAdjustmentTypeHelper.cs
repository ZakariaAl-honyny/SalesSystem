// -----------------------------------------------------------------------------
// InventoryAdjustmentTypeHelper.cs — البيت الواحد لخيارات نوع تسوية المخزون
// (RULE-N169 · RULE-N170 · RULE-N172 · RULE-N60)
//
// الهدف: القيمة الرقمية (byte الموافقة لتعداد InventoryAdjustmentType) والاسم العربي
// والسبب التلقائي ونص الإرشاد لكل نوع — تُعلَن مرة واحدة هنا وتستهلكها شاشة التسوية،
// فلا تُشتق القيمة من نص الزر (RULE-N60) ولا تتكرر النصوص في أي شاشة.
// -----------------------------------------------------------------------------

using SalesSystem.Common.Enums;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// خيار نوع تسوية مخزون واحد: القيمة الرقمية (<see cref="byte"/> الموافقة لتعداد
/// <see cref="InventoryAdjustmentType"/>) + الاسم العربي + السبب التلقائي + نص الإرشاد.
/// </summary>
public readonly record struct InventoryAdjustmentTypeOption(
    byte Value,
    string Name,
    string DefaultReason,
    string Description);

/// <summary>
/// البيت الواحد لخيارات نوع تسوية المخزون (<c>RULE-N169</c>…<c>RULE-N172</c>):
/// القيمة والاسم والسبب التلقائي ونص الشرح — تستهلكه شاشة التسوية وحدها فلا تُكرَّر
/// النصوص ولا تُشتق القيمة من نص الزر (<c>RULE-N60</c>).
/// </summary>
public static class InventoryAdjustmentTypeHelper
{
    /// <summary>نص إرشادي معروض عند عدم اختيار أي نوع بعد.</summary>
    public const string SelectionPrompt = "اختر نوع التسوية لعرض شرحه";

    /// <summary>إضافة (1): زيادة الكمية الفعلية عن المسجّل ⇒ تُضاف كمية للرصيد.</summary>
    public static readonly InventoryAdjustmentTypeOption Addition = new(
        (byte)InventoryAdjustmentType.Addition,
        "إضافة",
        "زيادة مخزون — إضافة كمية",
        "زيادة الكمية الفعلية عن المسجّل ⇒ تُضاف كمية للرصيد");

    /// <summary>خصم (2): الكمية الفعلية أقل من المسجّل ⇒ تُخصم من الرصيد.</summary>
    public static readonly InventoryAdjustmentTypeOption Deduction = new(
        (byte)InventoryAdjustmentType.Deduction,
        "خصم",
        "نقص مخزون — خصم كمية",
        "الكمية الفعلية أقل من المسجّل ⇒ تُخصم من الرصيد");

    /// <summary>تصحيح (3): ضبط الرصيد على الكمية الفعلية.</summary>
    public static readonly InventoryAdjustmentTypeOption Correction = new(
        (byte)InventoryAdjustmentType.Correction,
        "تصحيح",
        "تصحيح مخزون",
        "ضبط الرصيد على الكمية الفعلية");

    /// <summary>رصيد افتتاحي (4): إدخال بضاعة أول المدة.</summary>
    public static readonly InventoryAdjustmentTypeOption Opening = new(
        (byte)InventoryAdjustmentType.Opening,
        "رصيد افتتاحي",
        "رصيد افتتاحي",
        "إدخال بضاعة أول المدة — مسموح فقط لصنف رصيده صفر في المخزن");

    /// <summary>كل الأنواع بترتيب العرض (1 إضافة · 2 خصم · 3 تصحيح · 4 رصيد افتتاحي).</summary>
    public static readonly IReadOnlyList<InventoryAdjustmentTypeOption> All =
        new[] { Addition, Deduction, Correction, Opening };

    /// <summary>يبحث عن خيار النوع بقيمته الرقمية، أو <c>null</c> إن كانت القيمة غير معروفة — لا يرمي.</summary>
    public static InventoryAdjustmentTypeOption? Find(byte value)
    {
        foreach (var option in All)
        {
            if (option.Value == value) return option;
        }

        return null;
    }
}
