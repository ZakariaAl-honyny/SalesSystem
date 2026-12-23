// -----------------------------------------------------------------------------
// WindowLayoutOptions.cs — البيت الواحد **القابل للتغيير** لسلوك إطار النافذة
//                           وتوسيط عمود المحتوى (§2.49 · RULE-N247…N249 · RULE-N192 / RULE-N169)
//
// نفس نمط NavigationOptions في التنقل وThemePalette في الألوان: قيم تُعلَن مرة
// واحدة هنا، تُغيَّر بتعديل واحد، ويستهلكها كل النماذج عبر WindowLayoutHelper
// بلا أن تعرفها أي شاشة وبلا نسخة ثانية من المنطق في أي مكان.
//
//     WindowLayoutOptions (القيم الحيّة: الإطار + التوسيط + أسماء العناصر)
//            ↓
//     WindowLayoutHelper.Apply(form) — يقرأها عند كل تطبيق (يُستدعى من GreenThemeHelper.Apply)
//            ↓
//     النماذج (بلا تغيير: لا تعرف هذه القيم ولا تضبطها، والمصمّمات لا تُلمس)
//
// الأصل: الخيار 1 المعتمد من المالك (2026-12-23) — مصدر واحد لسلوك إطار النافذة
// (`FixedSingle` + `MaximizeBox` + `MinimizeBox`) وتوسيط عمود المحتوى (`tlpRoot` /
// `pnlContent`)، بعد اعتماد نمط `frmOpeningStock` معياراً موحداً لكل `frm*` عدا `frmMain`.
//
// قواعد ملزمة:
//   • لا ألوان ولا منطق واجهة هنا — إعدادات سلوكية ونصوص أسماء عناصر فقط.
//   • لا تضبط أي شاشة هذه القيم: تغييرها يحدث هنا مرة واحدة (أو من شاشة إعدادات مستقبلية).
//   • التغيير يسري عند التطبيق التالي بلا إعادة بناء أي شاشة، لأن المستهلك يقرأ
//     القيم الحيّة في كل نداء لا مرة واحدة عند الإقلاع.
// -----------------------------------------------------------------------------

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقيم إطار النافذة وتوسيط عمود المحتوى (<c>RULE-N192</c> · §2.49 · RULE-N247…N249) —
/// يُستهلك حصراً من <see cref="WindowLayoutHelper.Apply(Form?)"/>.
/// <para>
/// <b>لا تضبط أي شاشة هذه القيم</b>: هي افتراضيات نظامية تُعلَن هنا مرة واحدة، فتغييرها
/// في هذا الملف (أو من شاشة إعدادات مستقبلية) يسري على كل النماذج بلا لمس أي شاشة وبلا
/// أي مصمّم (<c>RULE-N169</c>…<c>RULE-N172</c>).
/// </para>
/// <para>
/// <b>تُقرأ حيّة عند كل تطبيق</b> لا مرة واحدة: تغيير أي قيمة هنا يظهر عند التطبيق التالي
/// بلا إعادة تشغيل وبلا إعادة فتح الشاشات.
/// </para>
/// </summary>
public static class WindowLayoutOptions
{
    // ═════════════════════════════════════════════════════════════════
    //  الافتراضيات المعلنة مرة واحدة (لا رقم سحري ولا قيمة مكرّرة)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>الافتراضي: إطار نافذة ثابت بأزرار التصغير/التكبير — نفس قيم الـ72 نموذجاً (§2.49).</summary>
    private const FormBorderStyle DefaultBorderStyle = FormBorderStyle.FixedSingle;

    /// <summary>الافتراضي: زر التكبير مفعّل.</summary>
    private const bool DefaultMaximizeBox = true;

    /// <summary>الافتراضي: زر التصغير مفعّل.</summary>
    private const bool DefaultMinimizeBox = true;

    /// <summary>الافتراضي: توسيط عمود المحتوى بين مساحتين متساويتين (§2.49).</summary>
    private const bool DefaultCenterContent = true;

    /// <summary>الافتراضي: اسم حاوية الجذر المُعلنة في المصمّم (<c>tlpRoot</c>) — ابن مباشر للنموذج.</summary>
    private const string DefaultRootControlName = "tlpRoot";

    /// <summary>الافتراضي: اسم حاوية المحتوى المُعلنة في المصمّم (<c>pnlContent</c>) — ابن مباشر لـ<c>tlpRoot</c>.</summary>
    private const string DefaultContentControlName = "pnlContent";

    /// <summary>الافتراضي: نسبة العمودين الجانبيين من عرض النموذج (50% / 50%).</summary>
    private const float DefaultOuterColumnPercent = 50F;

    /// <summary>النموذج الوحيد المستثنى بالاسم: <c>frmMain</c> (قشرة MDI — §2.49).</summary>
    private static readonly string[] DefaultExcludedFormNames = { "frmMain" };

    // ═════════════════════════════════════════════════════════════════
    //  القيم الحيّة (تُقرأ عند كل تطبيق — تُغيَّر بتعديل واحد)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>نمط إطار النافذة المطلوب تطبيقه على كل نموذج غير مستثنى (الافتراضي <c>FixedSingle</c>).</summary>
    public static FormBorderStyle BorderStyle { get; set; } = DefaultBorderStyle;

    /// <summary>حالة زر التكبير (الافتراضي <c>true</c>).</summary>
    public static bool MaximizeBox { get; set; } = DefaultMaximizeBox;

    /// <summary>حالة زر التصغير (الافتراضي <c>true</c>).</summary>
    public static bool MinimizeBox { get; set; } = DefaultMinimizeBox;

    /// <summary>
    /// هل يُوسَّط عمود المحتوى بعرضه الأصلي مع مساحتين متساويتين على الجانبين (الافتراضي <c>true</c>)؟
    /// عند <c>false</c> يقتصر التطبيق على إطار النافذة.
    /// </summary>
    public static bool CenterContent { get; set; } = DefaultCenterContent;

    /// <summary>
    /// اسم حاوية الجذر (<c>TableLayoutPanel</c> — ابن مباشر للنموذج) التي يعمل عليها التوسيط
    /// (الافتراضي <c>tlpRoot</c>). تُعلَن في المصمّم ولا تُنشأ وقت التشغيل.
    /// </summary>
    public static string RootControlName { get; set; } = DefaultRootControlName;

    /// <summary>
    /// اسم حاوية المحتوى (<c>Panel</c> — ابن مباشر لـ<see cref="RootControlName"/>) التي تُوضع
    /// في العمود الأوسط (الافتراضي <c>pnlContent</c>). تُعلَن في المصمّم ولا تُنشأ وقت التشغيل.
    /// </summary>
    public static string ContentControlName { get; set; } = DefaultContentControlName;

    /// <summary>
    /// نسبة العمود الجانبي الواحد من عرض النموذج (الافتراضي <c>50</c> ⇒ 50% يميناً و50% يساراً).
    /// تُقرأ حيّة عند كل تطبيق.
    /// </summary>
    public static float OuterColumnPercent { get; set; } = DefaultOuterColumnPercent;

    /// <summary>
    /// أسماء أنواع النماذج المستثناة من التطبيق (بمقارنة غير حساسة لحالة الأحرف) — الافتراضي
    /// <c>frmMain</c> وحده (قشرة MDI · §2.49). أي تغيير استثنائي لاحق يُضاف هنا لا في الشاشة.
    /// </summary>
    public static IReadOnlyList<string> ExcludedFormNames { get; set; } = DefaultExcludedFormNames;

    // ═════════════════════════════════════════════════════════════════
    //  دوال مساعدة
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// هل يُستثنى هذا النموذج من تطبيق الإطار والتوسيط؟ نعم إذا كان <c>null</c>، أو حاوياً
    /// لنماذج MDI (<c>frmMain</c>)، أو بلا إطار (<c>FormBorderStyle.None</c>)، أو اسم نوعه
    /// موجوداً في <see cref="ExcludedFormNames"/>.
    /// </summary>
    public static bool IsExcluded(Form? form)
    {
        if (form is null) return true;
        if (form.IsMdiContainer) return true;
        if (form.FormBorderStyle == FormBorderStyle.None) return true;

        var names = ExcludedFormNames;
        if (names is null || names.Count == 0) return false;

        var typeName = form.GetType().Name;
        for (int i = 0; i < names.Count; i++)
        {
            if (string.Equals(names[i], typeName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>
    /// يُعيد كل القيم إلى افتراضياتها المعلنة أعلاه — نقطة استرجاع واحدة
    /// (لم تُستهلك بعد؛ موجودة لشاشة إعدادات مستقبلية بلا منطق مكرّر في أي مكان).
    /// </summary>
    public static void ResetToDefaults()
    {
        BorderStyle = DefaultBorderStyle;
        MaximizeBox = DefaultMaximizeBox;
        MinimizeBox = DefaultMinimizeBox;
        CenterContent = DefaultCenterContent;
        RootControlName = DefaultRootControlName;
        ContentControlName = DefaultContentControlName;
        OuterColumnPercent = DefaultOuterColumnPercent;
        ExcludedFormNames = DefaultExcludedFormNames;
    }
}
