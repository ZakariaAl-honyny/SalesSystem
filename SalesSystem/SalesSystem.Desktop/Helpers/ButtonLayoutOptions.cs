// -----------------------------------------------------------------------------
// ButtonLayoutOptions.cs — البيت الواحد **القابل للتغيير** لحجم أزرار الشاشة على قد نصّها
//                           (RULE-N192 / RULE-N169…RULE-N172)
//
// نفس نمط NavigationOptions في التنقل وWindowLayoutOptions في إطار النافذة:
// قيم تُعلَن مرة واحدة هنا، تُغيَّر بتعديل واحد، ويستهلكها ButtonAutoSizeHelper
// بلا أن تعرفها أي شاشة وبلا نسخة ثانية من المنطق في أي مكان.
//
//     ButtonLayoutOptions (القيم الحيّة: الخط + الارتفاع + الحشوة + هامش الأمان)
//            ↓
//     ButtonAutoSizeHelper.Fit(button) — يقرأها عند كل تطبيق
//            ↓
//     الشاشات (بلا تغيير: لا تعرف هذه القيم ولا تضبطها، والمصمّمات تُزامن آلياً بنفس القيم)
//
// البيت الواحد لكل أزرار النظام — شكلها وحجمها على قد النص (RULE-N169…RULE-N172 · RULE-N192):
// يستهلكه GreenThemeHelper.Apply مركزيًا على كل زر في شجرة الشاشة، وReportUiStandardizer
// لأزرار الإجراءات، وFilterPanelHelper لزر التصفية المنشأ وقت التشغيل.
//
// قواعد ملزمة:
//   • لا ألوان ولا منطق واجهة هنا — إعدادات مقاسات ونصوص فقط.
//   • لا تضبط أي شاشة هذه القيم: تغييرها يحدث هنا مرة واحدة (أو من شاشة إعدادات مستقبلية).
//   • التغيير يسري عند التطبيق التالي بلا إعادة بناء أي شاشة، لأن المستهلك يقرأ
//     القيم الحيّة في كل نداء لا مرة واحدة عند الإقلاع.
// -----------------------------------------------------------------------------

using System.Drawing;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقيم حجم الأزرار على قد نصّها (<c>RULE-N192</c> · <c>RULE-N169</c>…<c>RULE-N172</c>) —
/// يُستهلك حصراً من <see cref="ButtonAutoSizeHelper"/>.
/// <para>
/// <b>لا تضبط أي شاشة هذه القيم</b>: هي افتراضيات نظامية تُعلَن هنا مرة واحدة، فتغييرها
/// في هذا الملف (أو من شاشة إعدادات مستقبلية) يسري على كل الأزرار بلا لمس أي شاشة وبلا
/// أي مصمّم.
/// </para>
/// <para>
/// <b>تُقرأ حيّة عند كل تطبيق</b> لا مرة واحدة: تغيير أي قيمة هنا يظهر عند التطبيق التالي
/// (أو عند تغيّر نص الزر) بلا إعادة تشغيل.
/// </para>
/// </summary>
public static class ButtonLayoutOptions
{
    // ═════════════════════════════════════════════════════════════════
    //  الافتراضيات المعلنة مرة واحدة (لا رقم سحري ولا قيمة مكرّرة)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>الافتراضي: خط الأزرار — Tahoma (RULE-N21).</summary>
    private const string DefaultFontFamilyName = "Tahoma";

    /// <summary>الافتراضي: مقاس خط الأزرار (10F — نفس خط أزرار المصمّمات).</summary>
    private const float DefaultFontSize = 10F;

    /// <summary>الافتراضي: نمط خط الأزرار (Bold — نفس خط أزرار المصمّمات).</summary>
    private const FontStyle DefaultFontStyle = FontStyle.Bold;

    /// <summary>الافتراضي: ارتفاع الزر (بكسل — نفس ارتفاع أزرار المصمّمات 35).</summary>
    private const int DefaultHeight = 35;

    /// <summary>الافتراضي: الحشوة الأفقية لكل جانب (بكسل — يمين + يسار معاً = 24).</summary>
    private const int DefaultHorizontalPadding = 12;

    /// <summary>الافتراضي: هامش أمان يُضاف لعرض النص المقيس (يمنع قصّ الحروف/الأيقونات).</summary>
    private const int DefaultSafetyWidth = 4;

    // ═════════════════════════════════════════════════════════════════
    //  القيم الحيّة (تُقرأ عند كل تطبيق — تُغيَّر بتعديل واحد)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>اسم عائلة خط الأزرار (الافتراضي <c>Tahoma</c> — RULE-N21).</summary>
    public static string FontFamilyName { get; set; } = DefaultFontFamilyName;

    /// <summary>مقاس خط الأزرار (الافتراضي <c>10F</c>).</summary>
    public static float FontSize { get; set; } = DefaultFontSize;

    /// <summary>نمط خط الأزرار (الافتراضي <c>Bold</c>).</summary>
    public static FontStyle FontStyle { get; set; } = DefaultFontStyle;

    /// <summary>ارتفاع الزر (الافتراضي <c>35</c> بكسل).</summary>
    public static int Height { get; set; } = DefaultHeight;

    /// <summary>
    /// الحشوة الأفقية لكل جانب (الافتراضي <c>12</c> بكسل — المجموع المضاف للعرض <c>24</c>).
    /// </summary>
    public static int HorizontalPadding { get; set; } = DefaultHorizontalPadding;

    /// <summary>
    /// هامش الأمان المضاف لعرض النص المقيس (الافتراضي <c>4</c> بكسل) — ارفعه إن قُصّ
    /// أي حرف أو إيموجي على بعض الأجهزة.
    /// </summary>
    public static int SafetyWidth { get; set; } = DefaultSafetyWidth;

    // ═════════════════════════════════════════════════════════════════
    //  دوال مساعدة
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يُعيد كل القيم إلى افتراضياتها المعلنة أعلاه — نقطة استرجاع واحدة
    /// (لم تُستهلك بعد؛ موجودة لشاشة إعدادات مستقبلية بلا منطق مكرّر في أي مكان).
    /// </summary>
    public static void ResetToDefaults()
    {
        FontFamilyName = DefaultFontFamilyName;
        FontSize = DefaultFontSize;
        FontStyle = DefaultFontStyle;
        Height = DefaultHeight;
        HorizontalPadding = DefaultHorizontalPadding;
        SafetyWidth = DefaultSafetyWidth;
    }
}
