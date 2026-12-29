// -----------------------------------------------------------------------------
// GreenThemeHelper.cs — الثيم الأخضر الموحّد لكل شاشات النظام (RULE-N50…RULE-N54)
//
// المصدر الوحيد لقيم الثيم الأخضر. ممنوع تكرار هذه الأرقام داخل أي شاشة؛
// الشاشات تستهلك الثوابت من هنا فقط (RULE-N54).
//
// 🎨 الألوان لم تبقَ ثوابت: كل عضو أدناه خاصية قراءة تمرّر القيمة الحيّة من
//     ThemePalette (المصدر الوحيد القابل للتغيير) — التعديل في اللوحة ينعكس
//     فوراً على كل الشاشات المفتوحة عبر ThemePalette.ApplyToOpenForms بلا
//     إعادة فتحها وبلا تعديل أي شاشة.
//
// ⚠️ ترتيب التطبيق إلزامي (RULE-N50):
//     ThemeHelper.ApplyMainFormStyle(this)   ← يفرض خط Segoe UI (ولا يمسّ خلفية النموذج)
//     ThemeHelper.ApplyButtonStyle(...)      ← يفرض Segoe UI على الأزرار
//     GreenThemeHelper.Apply(this)           ← يُستدعى **أخيراً** ليردّ الأخضر
//   لأن ThemeHelper يعمل في الاتجاه المعاكس (يُلغي ألوان المصمّم)، فأي تطبيق
//   للثيم الأخضر قبله سيُمحى بلا أثر.
//
// ⚠️ الشبكة الخضراء: بعد ApplyGrid(dgv) **يُمنع** استدعاء
//   ThemeHelper.ApplyDataGridViewStyle(dgv) — فهو يفرض رؤوساً رمادية
//   (248,249,250) وخط Segoe UI وخلفية بيضاء، فيمحو الثيم الأخضر (RULE-N51).
//
// ما لا تلمسه هذه الأداة (مملوك لكل شاشة حسب RULE-N22/RULE-N22a):
//   ReadOnly · AllowUserToAddRows · SelectionMode · MultiSelect · DataSource
//   وحالة أزرار الشاشة وآلة الحالة، وربط الأحداث، والخطوط الفردية لكل عنصر.
//
// حالة التعطيل (RULE-N43): Apply(container) تُوصِّل بعد Walk مظهر التعطيل الموحّد
//   KeyboardHelper.WireDisabledVisuals — كل حقل إدخال/زر معطّل يأخذ DisabledBack
//   و DisabledFore ويعود للونه الطبيعي عند التفعيل، بلا أي كود داخل الشاشة.
//
// الاستخدام النموذجي:
//     KeyboardHelper.WireEnterAsTab(this);
//     ...
//     ApplyStyles();                    // ينتهي بـ GreenThemeHelper.Apply(this)
//     GreenThemeHelper.ApplyGrid(dgvItems);
//     dgvItems.SelectionMode = DataGridViewSelectionMode.CellSelect; // إن كانت شاشة إدخال
// -----------------------------------------------------------------------------

using System.Drawing;
using System.Runtime.CompilerServices;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// الثيم الأخضر الرسمي للنظام: لوحة ألوان واحدة + أدوات تطبيق متكررة وآمنة،
/// مأخوذة حرفياً من شاشة الفاتورة المرجعية <c>frmAddUpdateSalesInvoice</c>.
/// </summary>
public static class GreenThemeHelper
{
    // ── لوحة الألوان (المصدر الوحيد — RULE-N54) ─────────────────────
    // كل عضو هنا **خاصية قراءة فقط** تمرّر القيمة الحيّة من ThemePalette
    // (المصدر الوحيد القابل للتغيير). لا لون حرفي في هذا الملف إطلاقاً (RULE-N112)،
    // فأي تغيير في اللوحة ينعكس فوراً على كل الأعضاء بلا تعديل أي شاشة.
    /// <summary>خلفية النموذج.</summary>
    public static Color FormBackground => ThemePalette.Get(ThemePalette.FrmMainColor);

    /// <summary>شريط العنوان.</summary>
    public static Color HeaderBackground => ThemePalette.Get(ThemePalette.HeaderBarColor);

    /// <summary>نص شريط العنوان ورؤوس الأعمدة.</summary>
    public static Color HeaderForeground => ThemePalette.Get(ThemePalette.HeaderTextColor);

    /// <summary>خلفية صناديق المجموعات (GroupBox) ولوحات الإدخال.</summary>
    public static Color GroupBackground => ThemePalette.Get(ThemePalette.GroupBoxColor);

    /// <summary>خلفية أشرطة الأدوات/الإجراءات ولوحات الحاويات.</summary>
    public static Color BarBackground => ThemePalette.Get(ThemePalette.BarBackgroundColor);

    /// <summary>خلفية الشبكة.</summary>
    public static Color GridBackground => ThemePalette.Get(ThemePalette.GridBackgroundColor);

    /// <summary>لون خطوط الشبكة.</summary>
    public static Color GridLine => ThemePalette.Get(ThemePalette.GridLineColor);

    /// <summary>لون الأسطر المتبادلة.</summary>
    public static Color GridAlternate => ThemePalette.Get(ThemePalette.GridAlternateRowColor);

    /// <summary>لون النص المميّز — يُقرأ حيّاً من <c>ThemePalette.TextStrongColor</c> عبر <c>ThemePalette.Get</c>.</summary>
    public static Color TextStrong => ThemePalette.Get(ThemePalette.TextStrongColor);

    /// <summary>خلفية الخلية/السطر المحدد.</summary>
    public static Color SelectionBack => ThemePalette.Get(ThemePalette.SelectionRowColor);

    /// <summary>خلفية إجراء معلوماتي (تركوازي) — زر «تصدير» في الشاشة المرجعية.</summary>
    public static Color ActionInfoBackground => ThemePalette.Get(ThemePalette.BtnInfoButtonColor);

    /// <summary>خلفية إجراء محايد (رمادي) — زر «إغلاق» (زر الخروج في الشاشة المرجعية).</summary>
    public static Color ActionNeutralBackground => ThemePalette.Get(ThemePalette.BtnCancelButtonColor);

    // ── ألوان حالة التعطيل (RULE-N43) — الاستثناء الوحيد لألوان وقت التشغيل ─────
    /// <summary>
    /// خلفية العنصر **المعطّل** (حقل إدخال أو زر) — رمادية موحّدة لكل النظام.
    /// <para>
    /// هذا اللون وهزيله <see cref="DisabledFore"/> هما **الاستثناء الوحيد** لقاعدة
    /// «التشغيل = المصمّم» (RULE-N140/RULE-N142): يُطبَّقان وقت التشغيل **فقط** ما دام
    /// <c>Enabled == false</c>، ولا يُعلَنان في أي <c>*.Designer.cs</c> لأن المصمّم لا
    /// يحفظ حالة التعطيل أصلاً (RULE-N134)، ولا يُنسخان داخل أي شاشة (RULE-N112).
    /// </para>
    /// <para>المستهلك الوحيد: <c>KeyboardHelper.WireDisabledVisual</c> عبر
    /// <c>KeyboardHelper.WireDisabledVisuals</c> الذي يُوصَّل تلقائياً من
    /// <see cref="Apply(Control)"/>.</para>
    /// </summary>
    public static Color DisabledBack => ThemePalette.Get(ThemePalette.DisabledBackColor);

    /// <summary>
    /// نص العنصر **المعطّل** (باهت) — رفيق <see cref="DisabledBack"/>، يُطبَّق معه
    /// وقت التشغيل فقط أثناء <c>Enabled == false</c> ولا يُعلَن في أي مصمّم.
    /// </summary>
    public static Color DisabledFore => ThemePalette.Get(ThemePalette.DisabledForeColor);

    // ---- ألوان الحالة الدلالية (RULE-N172 — مصدر واحد لكل حالة) ----
    // بيت واحد لكل «حالة» في النظام: لا تُكتب أي من هذه القيم في شاشة ولا في
    // clsInputFeedback ولا في ReportUiStandardizer. الشاشات تُوصَّل إليها في الموجة W8.
    /// <summary>حالة نجاح (نص/علم أخضر).</summary>
    public static Color StatusSuccess { get; } = Color.FromArgb(25, 135, 84);

    /// <summary>حالة خطأ (نص/علم أحمر).</summary>
    public static Color StatusDanger { get; } = Color.FromArgb(176, 42, 55);

    /// <summary>حالة تحذير (نص/علم كهرماني داكن).</summary>
    public static Color StatusWarning { get; } = Color.FromArgb(122, 90, 0);

    /// <summary>حالة معلومة (نص/علم أزرق).</summary>
    public static Color StatusInfo { get; } = Color.FromArgb(13, 110, 253);

    /// <summary>حالة محايدة (نص/علم رمادي داكن).</summary>
    public static Color StatusNeutral { get; } = Color.FromArgb(52, 73, 94);

    /// <summary>حالة باهتة/مسكوتة (نص ثانوي).</summary>
    public static Color StatusMuted { get; } = Color.FromArgb(108, 117, 125);

    /// <summary>
    /// خلفية وميض الرفض — مفتاح اللوحة الوحيد <see cref="ThemePalette.RejectBackgroundColor"/>
    /// (يُقرأ حيّاً، فيسري تغيير المالك فوراً). لون **حالة** لا يُعلَن في أي مصمّم (RULE-N154).
    /// يستهلكه <c>clsInputFeedback.ShowRejectTooltip</c> في كل مواضع الرفض في النظام.
    /// </summary>
    public static Color RejectBackground => ThemePalette.Get(ThemePalette.RejectBackgroundColor);

    // ---- خلفيات الحالة الدلالية (RULE-N172) ----
    // الرفيق الخلفي لكل حالة أعلاه — يُستهلك لخلفية صف/خلية/شريط حالة، ويبقى في
    // البيت الواحد نفسه فلا يُكتب أي منها داخل شاشة (RULE-N169).
    /// <summary>خلفية حالة نجاح.</summary>
    public static Color StatusSuccessBack { get; } = Color.FromArgb(235, 245, 235);

    /// <summary>خلفية حالة خطأ.</summary>
    public static Color StatusDangerBack  { get; } = Color.FromArgb(255, 200, 200);

    /// <summary>خلفية حالة تحذير.</summary>
    public static Color StatusWarningBack { get; } = Color.FromArgb(255, 252, 224);

    /// <summary>خلفية حالة معلومة.</summary>
    public static Color StatusInfoBack    { get; } = Color.FromArgb(222, 235, 247);

    /// <summary>خلفية حالة محايدة.</summary>
    public static Color StatusNeutralBack { get; } = Color.FromArgb(241, 242, 246);

    // ---- الدرجات المشبعة لألوان الحالة (RULE-N172 — بيت واحد لشارات الحالة) ----
    // تُستهلك لخلفية شارة الحالة (بنص أبيض) أو لنص حالة غامق. قيمها هي نفس القيم
    // الحرفية التي كانت مكتوبة داخل الشاشات (ForestGreen · Goldenrod · Firebrick ·
    // SlateGray) ⇒ لا تغيّر بصرياً إطلاقاً، لكنها لم تبقَ مكرّرة في أي شاشة (RULE-N169).
    /// <summary>حالة نجاح مشبعة (خلفية شارة «متوفر/مرحّل/مستلم») — ForestGreen اليوم.</summary>
    public static Color StatusSuccessStrong { get; } = Color.FromArgb(34, 139, 34);

    /// <summary>حالة تحذير مشبعة (خلفية شارة «محدود/قيد النقل») — Goldenrod اليوم.</summary>
    public static Color StatusWarningStrong { get; } = Color.FromArgb(218, 165, 32);

    /// <summary>حالة خطر مشبعة (خلفية شارة «نفد/ملغي») — Firebrick اليوم.</summary>
    public static Color StatusDangerStrong { get; } = Color.FromArgb(178, 34, 34);

    /// <summary>حالة محايدة مشبعة (خلفية شارة «مسودة») — SlateGray اليوم.</summary>
    public static Color StatusNeutralStrong { get; } = Color.FromArgb(112, 128, 144);

    // ---- إشارة الرقم: موجب/سالب (RULE-N172 — بيت واحد) ----
    // لون «زيادة/نقص» في شبكات الحركات والمبالغ المستحقة: لا يُكتب Color.Green/Color.Red
    // داخل أي شاشة — القيم نفسها محفوظة حرفياً فلا تغيير بصري.
    /// <summary>رقم موجب (زيادة مخزون · لا مستحق) — Green اليوم.</summary>
    public static Color StatusPositive { get; } = Color.FromArgb(0, 128, 0);

    /// <summary>رقم سالب (نقص مخزون · مستحق على العميل) — Red اليوم.</summary>
    public static Color StatusNegative { get; } = Color.FromArgb(255, 0, 0);

    /// <summary>موجب غامق (مؤشر «مقفل» غير المحرَّر) — DarkGreen اليوم.</summary>
    public static Color StatusPositiveDeep { get; } = Color.FromArgb(0, 100, 0);

    // ---- درجتان محايدتان إضافيتان (RULE-N172) ----
    // تُستهلك لنص ثانوي/تلميح على سطح الملصق ولحالة «مسودة» غير المشبعة.
    /// <summary>نص باهت أفتح (تلميح · حالة «مسودة» في محرر الفاتورة) — Gray اليوم.</summary>
    public static Color StatusMutedSoft { get; } = Color.FromArgb(128, 128, 128);

    /// <summary>نص باهت أغمق (سطر معلومات على ملصق الباركود) — DimGray اليوم.</summary>
    public static Color StatusMutedDeep { get; } = Color.FromArgb(105, 105, 105);

    // ---- ألوان السطر «غير النشط» في شبكات الأدلة (RULE-N169 — بيت واحد) ----
    // لونا «حالة» لا لونا تصميم: يعيشان هنا مرة واحدة فقط، ولأنهما لونا حالة لا يُعلنان
    // في أي *.Designer.cs ولا يُستهلكان من ThemePalette (كألوان Status* أعلاه).
    /// <summary>
    /// خلفية السطر **غير النشط** (سجل معطّل) في شبكات الأدلة — رمادية محايدة موحّدة لكل النظام.
    /// <para>
    /// <b>هذا هو البيت الواحد لهذا اللون</b> (<c>RULE-N54</c>/<c>RULE-N169</c>/<c>RULE-N172</c>):
    /// ممنوع كتابة <c>Color.MistyRose</c> أو أي رمادي محلي داخل أي شاشة؛ الشاشة تطلب رمّد
    /// السطور المعطّلة بسطر واحد — <c>GridRowHelper.ApplyInactiveRowStyle(dgv)</c> — وهو يقرأ
    /// هذا اللون من هنا.
    /// </para>
    /// <para>
    /// لون حالة دلالية لا لون تصميم: لا يأتي من <see cref="ThemePalette"/> ولا يتغيّر مع لوحة
    /// ألوان النظام (مثل ألوان <c>Status*</c> أعلاه)، لأنه يعني «سجل معطّل» لا «سطح شاشة»،
    /// ولا يُعلَن في <c>*.Designer.cs</c> لأن السطور تُلوَّن وقت التشغيل من بياناتها فقط.
    /// </para>
    /// </summary>
    public static Color InactiveRowBack { get; } = Color.FromArgb(238, 238, 238);

    /// <summary>
    /// نص السطر **غير النشط** (سجل معطّل) — رفيق <see cref="InactiveRowBack"/> ويُطبَّق معه
    /// على <c>ForeColor</c> و<c>SelectionForeColor</c> للسطر.
    /// <para>
    /// <b>هذا هو البيت الواحد لهذا اللون</b> (<c>RULE-N169</c>): المستهلك الوحيد
    /// <c>GridRowHelper.ApplyInactiveRowStyle</c> — ممنوع <c>Color.DarkRed</c> أو أي رمادي
    /// محلي داخل شاشة، وممنوع نسخ قيمته في أي ملف ثانٍ (<c>RULE-N112</c>/<c>RULE-N172</c>).
    /// </para>
    /// </summary>
    public static Color InactiveRowFore { get; } = Color.FromArgb(110, 112, 116);

    /// <summary>أسماء شريط العنوان/العنوان التي يُطبَّق عليها <see cref="ApplyHeader"/>.</summary>
    private static readonly HashSet<string> HeaderLabelNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "lblMode", "lblTitle", "lblHeader", "lblPageTitle"
    };

    /// <summary>
    /// ألوان الحاويات الخمسة في اللوحة (الدور + المفتاح). تُقرأ قيمها الافتراضية من
    /// <see cref="ThemePalette.Definitions"/> — لا جدول قيم ثانٍ هنا (RULE-N112).
    /// </summary>
    private static readonly string[] ContainerRoleKeys =
    {
        ThemePalette.FrmMainColor,
        ThemePalette.BarBackgroundColor,
        ThemePalette.GroupBoxColor,
        ThemePalette.GridBackgroundColor,
        ThemePalette.HeaderBarColor
    };

    /// <summary>القيم الافتراضية لألوان الحاويات (مفتاح ← قيمة المصمّم الأصلية).</summary>
    private static readonly Dictionary<string, Color> PaletteDefaults = BuildPaletteDefaults();

    private static Dictionary<string, Color> BuildPaletteDefaults()
    {
        var map = new Dictionary<string, Color>(StringComparer.Ordinal);
        foreach (var definition in ThemePalette.Definitions)
            map[definition.Key] = definition.DefaultValue;

        return map;
    }

    // ═════════════════════════════════════════════════════════════════
    //  Apply — للشاشة كاملة
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يطبّق الثيم الأخضر على النموذج وكل شجرة عناصره. آمن للاستدعاء المتكرر
    /// (idempotent)، ولا يلمس خطوط العناصر الفردية ولا سلوك الشبكات.
    /// يجب أن يُستدعى **بعد** <see cref="ThemeHelper"/> (يفرض أبيض/Segoe UI).
    /// </summary>
    public static void Apply(Form form)
    {
        if (form == null) return;
        Apply((Control)form);   // نفس السلوك تماماً — الحاويات والعناوين والشبكات

        // RULE-N142 → RULE-N139: أزرار النموذج تتبع لوحة الألوان **عند كل فتح شاشة**،
        // لا بعد «حفظ الألوان» وحده. القرار كله — «هل خلفية هذا الزر لون زرٍّ من اللوحة
        // (حيّاً أو افتراضياً أو سابقاً أو افتراضياً متقاعداً)؟» — يعيش في
        // ThemePalette.ButtonKeyFor وحده، والزر المخصّص يبقى بلا لمس. لا لون حرفي هنا:
        // هذا الملف يستهلك اللوحة ولا يملك أي قيمة (RULE-N112 / RULE-N169).
        try
        {
            ThemePalette.RepaintThemeButtons(form);
        }
        catch (Exception ex)
        {
            // لا نُفشل فتح الشاشة بسبب لون: نُسجّل الخطأ فقط.
            Serilog.Log.Error(ex, "تعذر إعادة تلوين أزرار الشاشة من لوحة الألوان");
        }

        // §2.49 (RULE-N247…N249): مصدر سلوك إطار النافذة وتوسيط عمود المحتوى لكل النماذج —
        // يُطبَّق هنا مرة واحدة لكل شاشة تنتهي بـ Apply(this)، وبآمانه الخاص (لا يُسقط
        // الشاشة عند خطأ)، ولا يُنشئ أي عنصر: يعمل على tlpRoot/pnlContent المُعلنتين في المصمّم.
        WindowLayoutHelper.Apply(form);
    }

    /// <summary>
    /// نسخة الحاويات غير النموذجية (UserControl / Panel): تُطبّق نفس قواعد
    /// <see cref="Apply(Form)"/> على أي <see cref="Control"/> حاضن — تُستهلك من
    /// المكوّنات القابلة للتضمين مثل <c>ctrlDashboard</c> (RULE-N69).
    /// آمنة للاستدعاء المتكرر (idempotent).
    /// </summary>
    public static void Apply(Control container)
    {
        if (container == null) return;

        try
        {
            container.BackColor = FormBackground;

            // RULE-N21: خط Tahoma — نغيّره فقط إن كان ThemeHelper قد فرض Segoe UI.
            if (container.Font != null
                && string.Equals(container.Font.FontFamily.Name, "Segoe UI", StringComparison.OrdinalIgnoreCase))
            {
                container.Font = new Font("Tahoma", container.Font.Size);
            }

            Walk(container);

            // RULE-N43: مظهر التعطيل الموحّد (خلفية رمادية + نص باهت) لكل حقل إدخال
            // وزر في الشجرة — يُوصَّل مرة واحدة من هنا، فأي شاشة تنتهي بـ Apply(this)
            // تحصل عليه بلا كود داخلها وبلا لون مكرر (RULE-N112 / RULE-N98).
            KeyboardHelper.WireDisabledVisuals(container);
        }
        catch (Exception ex)
        {
            // لا نُفشل فتح الشاشة بسبب لون: نُسجّل الخطأ فقط.
            Serilog.Log.Error(ex, "تعذر تطبيق الثيم الأخضر");
        }
    }

    /// <summary>يمشي على شجرة العناصر recursively ويطبّق الألوان العامة.</summary>
    private static void Walk(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            // لوحة التحميل الشفافة (Color.FromArgb(100,255,255,255)) تُترك كما هي:
            // إعادة رسمها بلون الشريط المعتم تُلغي الشفافية وتُحوّلها إلى طبقة صلبة
            // تحجب الشبكة. القاعدة على الخلفيات المعتمة فقط، ولا تمسّ RULE-N52/N54.
            bool translucent = child.BackColor.A < 255;

            // ترتيب الحالات مشروط: الأكثر تخصيصاً أولاً (FlowLayoutPanel قبل Panel).
            // ولا تُعاد تلوين حاوية لم يلوّنها المصمّم — وإلا صار التشغيل رمادياً بخلاف
            // المصمّم (RULE-N134 / RULE-N139).
            //
            // قرار المالك (2026-11-20): «استخدم frmMainColor لكل الشاشات» — كل حاوية
            // تأخذ **لون خلفية الشاشة** لا لونا شريطياً أفتح، لأن هذه الحاويات تغطي
            // معظم مساحة العميل؛ فبقاؤها على BarBackground/GroupBackground يجعل تغيير
            // FrmMainColor بلا أثر مرئي («بعض الشاشات لا يتغيّر لونها»).
            // BarBackground/GroupBackground تبقى معلنة لأنهما يخدمان بيوتا أخرى
            // (شريط القوائم · شريط تنقل التقارير · البلاطات المبنية وقت التشغيل).
            switch (child)
            {
                case FlowLayoutPanel:
                case TableLayoutPanel:
                    if (!translucent && ShouldRepaint(child)) child.BackColor = FormBackground;
                    break;

                case Panel:
                    if (!translucent && ShouldRepaint(child)) child.BackColor = FormBackground;
                    break;

                case GroupBox:
                    if (!translucent && ShouldRepaint(child)) child.BackColor = FormBackground;
                    break;

                case DataGridView grid:
                    ApplyGrid(grid);
                    break;
            }

            // RULE-N169…RULE-N172 · RULE-N192: مقاس كل زر من البيت الواحد
            // ButtonAutoSizeHelper (AutoSize GrowAndShrink + ارتفاع ثابت 35 من
            // ButtonLayoutOptions) — لا أرضية لعرض المصمّم ولا منطق مقاس هنا.
            if (child is Button walkButton)
                ButtonAutoSizeHelper.Fit(walkButton);

            if (child is Label lbl && IsHeaderLabel(lbl))
                ApplyHeader(lbl);

            if (child.HasChildren)
                Walk(child);
        }
    }

    /// <summary>
    /// هل يجوز للثيم إعادة تلوين هذه الحاوية؟ (RULE-N51a / RULE-N139)
    /// <para>
    /// لا — في حالتين: (1) الحاوية **ترث** خلفية أبيها لأن المصمّم لم يضبط لها لوناً
    /// («Ambient»)، (2) المصمّم لوّنها بلونٍ خاص خارج لوحة الثيم.
    /// </para>
    /// <para>
    /// السبب: فرض لون الثيم على حاوية ورثت الأخضر من النموذج يحوّل الشاشة وقت التشغيل
    /// إلى درجات رمادية باهتة، بينما المصمّم يبدو أخضر — وهو عيب «المصمّم ≠ وقت
    /// التشغيل» بعينه.
    /// </para>
    /// <para>
    /// «لون من لوحة الثيم» في <see cref="IsThemeColor"/> يعني: القيمة الحيّة **أو**
    /// القيمة الافتراضية **أو** قيمة سبق أن طبّقتها اللوحة — فاللون الحرفي في
    /// <c>*.Designer.cs</c> هو الافتراضي دائماً، ويصبح هو نفسه «قديماً» بعد أول تطبيق
    /// فتتبعه الحاوية في التغييرات المتتالية (RULE-N134: المصمّم = وقت التشغيل).
    /// </para>
    /// </summary>
    private static bool ShouldRepaint(Control child)
    {
        // لا يُشترط أن تكون الحاوية مفعّلة: شاشات frm*Master تُعطّل حاوية المحرّر في
        // وضع العرض، فكانت تبقى على لون الشاشة القديم بعد تغيير لوحة الألوان (عيب
        // «الشاشة لا تتغيّر»). الحاويات وحدها تصل إلى هنا — حقول الإدخال لا يُعاد
        // تلوينها في هذا المسار — ومظهر **تعطيل** الحقول/الأزرار يملكه
        // KeyboardHelper.WireDisabledVisuals (RULE-N154)، فلا تعارض.
        var parent = child.Parent;
        if (parent is null) return false;

        // Control.BackColor يُعيد لون الأب ما لم تُضبط الخاصية (Ambient) → تُترك للتوريث.
        if (child.BackColor.ToArgb() == parent.BackColor.ToArgb()) return false;

        // لون خاص من المصمّم (ليس من لوحة الثيم) → يُترك كما هو.
        return IsThemeColor(child.BackColor);
    }

    /// <summary>
    /// هل اللون من لوحة الثيم الرسمية؟ (RULE-N54: المصدر الوحيد للقيم)
    /// <para>
    /// يطابق عند: (1) القيمة الحيّة للدور — حاوية أُعيد تلوينها في تطبيق سابق،
    /// (2) <b>القيمة الافتراضية</b> من <see cref="ThemePalette.Definitions"/> — وهي
    /// اللون الحرفي الذي كتبه المصمّم، (3) آخر قيمة طبّقتها اللوحة في
    /// <see cref="ThemePalette.ApplyToOpenForms"/> — فتتبع الحاوية التغيير الثاني
    /// والثالث أيضاً بلا إعادة فتح الشاشة، (4) <b>قيمة افتراضية متقاعدة</b> —
    /// افتراضي سبق شحنه ثم تغيّر (<see cref="ThemePalette.IsRetiredDefault"/>):
    /// المصمّم ما زال يحمل اللون القديم حرفياً، فيبقى «لون ثيم» يُعاد تلوينه بلا
    /// تعديل أي مصمّم.
    /// </para>
    /// <para>
    /// بلا (2) تصبح <c>groupBoxColor</c>/<c>barBackgroundColor</c> بلا أثر: اللون الحرفي
    /// في المصمّم هو الافتراضي، فلا يطابق القيمة الحيّة بعد أي تغيير، فتُترك الحاوية
    /// على لونها القديم إلى الأبد (قبل إعادة الفتح وبعدها). وبلا (3) يقتصر الأثر على
    /// أول تغيير فقط.
    /// </para>
    /// </summary>
    private static bool IsThemeColor(Color color)
    {
        int argb = color.ToArgb();

        // (1) القيم الحيّة للدور.
        if (argb == FormBackground.ToArgb()
            || argb == BarBackground.ToArgb()
            || argb == GroupBackground.ToArgb()
            || argb == GridBackground.ToArgb()
            || argb == HeaderBackground.ToArgb())
        {
            return true;
        }

        foreach (var key in ContainerRoleKeys)
        {
            // (2) القيمة الافتراضية = اللون الحرفي في *.Designer.cs.
            if (PaletteDefaults.TryGetValue(key, out var fallback) && fallback.ToArgb() == argb)
                return true;

            // (3) قيمة سبق أن طبّقتها اللوحة على الحاويات.
            if (ThemePalette.WasAppliedValue(key, color))
                return true;

            // (4) افتراضية متقاعدة: لون المصمّم مكتوب بقيمة افتراضية سبق شحنها —
            //     يبقى «لون ثيم» فيُعاد تلوينه بلا تعديل أي *.Designer.cs (RULE-N139).
            if (ThemePalette.IsRetiredDefault(key, color))
                return true;
        }

        return false;
    }

    private static bool IsHeaderLabel(Label label)
        => !string.IsNullOrEmpty(label.Name) && HeaderLabelNames.Contains(label.Name);

    // ═════════════════════════════════════════════════════════════════
    //  ApplyGrid — للشبكة
    // ═════════════════════════════════════════════════════════════════

    // ── ارتفاع رؤوس الأعمدة تلقائياً (التفاف نص العنوان بلا قطع) ─────
    // كل الشبكات في النظام تحصل على الالتفاف + الارتفاع المحسوب من هنا فقط؛
    // لا شاشة تكتب ارتفاعاً حرفياً ولا WrapMode لنفسها (RULE-N169/RULE-N172).
    private const int MinGridHeaderHeight = 45;
    private const int MaxGridHeaderHeight = 110;
    private const int GridHeaderHorizontalPadding = 18;
    private const int GridHeaderVerticalPadding = 12;

    private static readonly ConditionalWeakTable<DataGridView, GridHeaderState> GridHeaderStates = new();

    private sealed class GridHeaderState
    {
        /// <summary>حساب/ضبط جارٍ الآن — يمنع إعادة الدخول والحلقات.</summary>
        public bool IsUpdating;

        /// <summary>يوجد حساب مؤجَّل مُنتظر التنفيذ (Pending).</summary>
        public bool Pending;

        /// <summary>تمت جدولة تنفيذ مؤجَّل عبر BeginInvoke (حارس تكرار لكل شبكة).</summary>
        public bool Scheduled;
    }

    /// <summary>
    /// نمط الشبكة الأخضر (بديل <see cref="ThemeHelper.ApplyDataGridViewStyle"/>).
    /// لا تلمس <c>ReadOnly</c> ولا <c>AllowUserToAddRows</c> ولا <c>SelectionMode</c>
    /// ولا <c>MultiSelect</c> ولا <c>DataSource</c> — كل شاشة تعلن سلوكها بنفسها
    /// حسب RULE-N22/RULE-N22a (RULE-N52).
    /// </summary>
    public static void ApplyGrid(DataGridView dgv)
    {
        if (dgv == null) return;

        try
        {
            dgv.BackgroundColor = GridBackground;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = GridLine;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ── الرؤوس ──
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ThemePalette.Get(ThemePalette.GridHeaderColor);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ThemePalette.Get(ThemePalette.GridHeaderColor);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ThemePalette.Get(ThemePalette.GridHeaderTextColor);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = ThemePalette.Get(ThemePalette.GridHeaderTextColor);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // ── الخلايا ──
            dgv.DefaultCellStyle.BackColor = ThemePalette.Get(ThemePalette.GridCellBackgroundColor);
            dgv.DefaultCellStyle.ForeColor = ThemePalette.Get(ThemePalette.GridCellTextColor);
            dgv.DefaultCellStyle.Font = new Font("Tahoma", 10F);
            ApplySelectionColors(dgv);
            dgv.RowTemplate.Height = 32;

            // ── الأسطر المتبادلة ──
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAlternate;

            // ── رؤوس الأعمدة: التفاف النص + ارتفاع محسوب تلقائياً (RULE-N172 — بيت واحد) ──
            AttachGridHeaderAutoHeight(dgv);
            RecalculateGridHeaderHeight(dgv);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تطبيق ثيم الشبكة الأخضر");
        }
    }

    /// <summary>
    /// يُوصِّل أحداث تغيّر تخطيط الشبكة **مرة واحدة** لكل شبكة (سجل ضعيف بلا تسريب ذاكرة)،
    /// فيُعاد حساب ارتفاع رؤوس الأعمدة بعد أي تغيير في العرض أو الأعمدة أو الربط.
    /// </summary>
    private static void AttachGridHeaderAutoHeight(DataGridView dgv)
    {
        if (dgv is null || dgv.IsDisposed) return;
        if (GridHeaderStates.TryGetValue(dgv, out _)) return;

        GridHeaderStates.Add(dgv, new GridHeaderState { IsUpdating = false });
        dgv.ColumnWidthChanged += OnGridHeaderLayoutChanged;
        dgv.ColumnAdded += OnGridHeaderLayoutChanged;
        dgv.ColumnRemoved += OnGridHeaderLayoutChanged;
        dgv.DataBindingComplete += OnGridHeaderLayoutChanged;
        dgv.Resize += OnGridHeaderLayoutChanged;
        dgv.Layout += OnGridHeaderLayoutChanged;
    }

    /// <summary>
    /// معالج موحّد لأحداث تخطيط الشبكة: **لا يضبط الارتفاع داخل حدث التخطيط متزامناً**
    /// (ضبط <c>ColumnHeadersHeight</c> أثناء تخطيط/تغيير عرض عمود تلقائي يرمي
    /// <c>InvalidOperationException: This operation cannot be performed while an auto-filled
    /// column is being resized</c>) — بل يُجدوِل الحساب بعد انتهاء التخطيط عبر
    /// <c>BeginInvoke</c> مع حارس تكرار واحد لكل شبكة.
    /// </summary>
    private static void OnGridHeaderLayoutChanged(object? sender, EventArgs e)
    {
        if (sender is DataGridView dgv)
            ScheduleGridHeaderRecalculation(dgv);
    }

    /// <summary>
    /// جدولة إعادة حساب ارتفاع رؤوس الأعمدة **بعد** انتهاء التخطيط/تغيير العرض
    /// (مسار آمن لكل أحداث Layout/Resize/ColumnWidthChanged/ColumnAdded/ColumnRemoved/DataBindingComplete).
    /// حارس تكرار (<see cref="GridHeaderState.Scheduled"/> · <see cref="GridHeaderState.Pending"/>)،
    /// وحماية من الشبكة المُفرَّغة/بلا مقبض/من خيط آخر.
    /// </summary>
    private static void ScheduleGridHeaderRecalculation(DataGridView dgv)
    {
        if (dgv is null || dgv.IsDisposed || dgv.Disposing) return;
        if (!GridHeaderStates.TryGetValue(dgv, out var state)) return;

        // داخل حساب جارٍ (منه انطلقت أحداث التخطيط نفسها) — لا نُعيد الجدولة فلا حلقة
        if (state.IsUpdating) return;

        state.Pending = true;

        // طلب مؤجَّل مسبقاً — يستهلك كل الأحداث المتقاربة في تنفيذ واحد
        if (state.Scheduled) return;

        // بلا مقبض بعد: الحساب المباشر في ApplyGrid يُغطي أول تطبيق، وأول حدث بعد
        // إنشاء المقبض يُعيد الجدولة تلقائياً.
        if (!dgv.IsHandleCreated) return;

        state.Scheduled = true;
        try
        {
            dgv.BeginInvoke(new Action(() =>
            {
                state.Scheduled = false;

                if (dgv.IsDisposed || dgv.Disposing)
                {
                    state.Pending = false;
                    return;
                }

                if (!state.Pending) return;
                state.Pending = false;

                if (state.IsUpdating) return;

                bool applied;
                state.IsUpdating = true;
                try
                {
                    applied = ApplyMeasuredGridHeaderHeight(dgv);
                }
                finally
                {
                    state.IsUpdating = false;
                }

                // تعذّر الضبط المباشر (تخطيط/تغيير عرض جارٍ): أَعِد الجدولة بعد انتهائه
                if (!applied) ScheduleGridHeaderRecalculation(dgv);
            }));
        }
        catch (ObjectDisposedException)
        {
            // ObjectDisposedException مشتق من InvalidOperationException — يُلتقط أولاً
            // أُغلق المقبض أو فُرِّغت الشبكة بين الفحص والجدولة
            state.Scheduled = false;
        }
        catch (InvalidOperationException)
        {
            // أُغلق المقبض أو فُرِّغت الشبكة بين الفحص والجدولة
            state.Scheduled = false;
        }
    }

    /// <summary>
    /// يحسب ارتفاع رؤوس الأعمدة من أطول نص عنوان بعد التفاف سطره على عرض عموده
    /// (بحدّ أدنى <see cref="MinGridHeaderHeight"/> وحدّ أعلى <see cref="MaxGridHeaderHeight"/>).
    /// يقيس بالنص الفعلي لكل عمود — فلا يُقطع عنوان عربي طويل بلا حاجة.
    /// <para>
    /// يُستدعى من التطبيق الأولي (<see cref="ApplyGrid"/>) فقط؛ وإن رفضت الشبكة الضبط المباشر
    /// (لأنها في منتصف تغيير عرض عمود تلقائي) يُعاد عبر المسار المؤجَّل بلا تسجيل استثناء.
    /// </para>
    /// </summary>
    private static void RecalculateGridHeaderHeight(DataGridView dgv)
    {
        if (dgv is null || dgv.IsDisposed || dgv.Disposing || !dgv.ColumnHeadersVisible) return;
        if (!GridHeaderStates.TryGetValue(dgv, out var state) || state.IsUpdating) return;

        bool applied;
        state.IsUpdating = true;
        try
        {
            applied = ApplyMeasuredGridHeaderHeight(dgv);
        }
        finally
        {
            state.IsUpdating = false;
        }

        // تعذّر الضبط المباشر (تخطيط/تغيير عرض جارٍ): يُؤجَّل الحساب إلى ما بعد انتهائه
        if (!applied) ScheduleGridHeaderRecalculation(dgv);
    }

    /// <summary>
    /// قياس رؤوس الأعمدة وضبط <c>ColumnHeadersHeight</c>. يُعيد <c>false</c> إن كانت الشبكة
    /// في منتصف تخطيط/تغيير عرض عمود تلقائي (استثناء إطار العمل المتوقع) — فيُؤجَّل الحساب
    /// بدل تسجيله كخطأ. الاستثناءات الأخرى تُسجَّل مرة واحدة وتُستهلك بلا إعادة محاولة.
    /// </summary>
    private static bool ApplyMeasuredGridHeaderHeight(DataGridView dgv)
    {
        try
        {
            var defaultHeaderFont = dgv.ColumnHeadersDefaultCellStyle.Font ?? dgv.Font;
            int needed = 0;

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column is null || !column.Visible) continue;

                var headerText = column.HeaderText;
                if (string.IsNullOrWhiteSpace(headerText)) continue;

                var headerFont = column.HeaderCell?.InheritedStyle?.Font ?? defaultHeaderFont;
                int availableWidth = column.Width - GridHeaderHorizontalPadding;
                if (availableWidth < 1) availableWidth = 1;

                var measured = TextRenderer.MeasureText(
                    headerText,
                    headerFont,
                    new Size(availableWidth, int.MaxValue),
                    TextFormatFlags.WordBreak);

                int columnHeight = measured.Height + GridHeaderVerticalPadding;
                if (columnHeight > needed) needed = columnHeight;
            }

            int targetHeight = Math.Max(MinGridHeaderHeight, needed);
            if (targetHeight > MaxGridHeaderHeight) targetHeight = MaxGridHeaderHeight;

            if (dgv.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.DisableResizing)
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            if (dgv.ColumnHeadersHeight != targetHeight)
                dgv.ColumnHeadersHeight = targetHeight;

            return true;
        }
        catch (InvalidOperationException)
        {
            // الشبكة في منتصف تغيير عرض عمود تلقائي/تخطيط — نؤجل بدل تسجيل استثناء
            return false;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر ضبط ارتفاع رؤوس الشبكة تلقائياً: {Grid}", dgv?.Name);
            return true;
        }
    }

    /// <summary>
    /// لون التحديد على **مستوى الشبكة ثم كل عمود على حِدة**: يُطبَّق لون السطر المحدد
    /// ونص الخلية من اللوحة، ولا يُلمس لون مخصّص كتبه المصمّم لعمود أو للشبكة
    /// (RULE-N139/RULE-N142).
    /// <para>
    /// السبب: عمود له <c>DefaultCellStyle</c> خاص يبقى على لون تحديد قديم (أو
    /// <see cref="Color.Empty"/>) فيختلف عن بقية الشبكة بعد تغيير لوحة الألوان —
    /// والشاشات لا تُعدّل ولا عمود واحد.
    /// </para>
    /// </summary>
    private static void ApplySelectionColors(DataGridView dgv)
    {
        var selectionBack = ThemePalette.Get(ThemePalette.SelectionRowColor);
        var selectionFore = ThemePalette.Get(ThemePalette.GridCellTextColor);

        if (IsPaletteOwnedColor(dgv.DefaultCellStyle.SelectionBackColor, ThemePalette.SelectionRowColor))
            dgv.DefaultCellStyle.SelectionBackColor = selectionBack;

        if (IsPaletteOwnedColor(dgv.DefaultCellStyle.SelectionForeColor, ThemePalette.GridCellTextColor))
            dgv.DefaultCellStyle.SelectionForeColor = selectionFore;

        foreach (DataGridViewColumn column in dgv.Columns)
        {
            var style = column?.DefaultCellStyle;
            if (style is null) continue;

            if (IsPaletteOwnedColor(style.SelectionBackColor, ThemePalette.SelectionRowColor))
                style.SelectionBackColor = selectionBack;

            if (IsPaletteOwnedColor(style.SelectionForeColor, ThemePalette.GridCellTextColor))
                style.SelectionForeColor = selectionFore;
        }
    }

    /// <summary>
    /// هل لون التحديد الحالي «مملوك للوحة» فيجوز إعادة كتابته؟ نعم إذا كان:
    /// (1) <see cref="Color.Empty"/> (لم يضبطه المصمّم)، (2) القيمة الحيّة للمفتاح،
    /// (3) افتراضي المفتاح، (4) أي قيمة حيّة أو افتراضية لأي مفتاح في اللوحة،
    /// (5) قيمة سبق أن طبّقتها اللوحة، (6) <b>قيمة افتراضية متقاعدة</b> للمفتاح أو
    /// لأي مفتاح في اللوحة (<see cref="ThemePalette.IsRetiredDefault"/>) — لون تحديد
    /// قديم حرفي في المصمّم يُعاد تلوينه بلا مسّ المصمّم. أي لون آخر = لون مصمّم
    /// مخصّص ⇒ يُترك.
    /// </summary>
    private static bool IsPaletteOwnedColor(Color color, string key)
    {
        if (color.IsEmpty) return true;

        // (6) افتراضية متقاعدة لهذا المفتاح ⇒ لون مصمّم قديم يُعاد تلوينه.
        if (ThemePalette.IsRetiredDefault(key, color)) return true;

        int argb = color.ToArgb();

        if (ThemePalette.Get(key).ToArgb() == argb) return true;
        if (ThemePalette.DefaultFor(key).ToArgb() == argb) return true;
        if (ThemePalette.WasAppliedValue(key, color)) return true;

        foreach (var definition in ThemePalette.Definitions)
        {
            if (definition.DefaultValue.ToArgb() == argb) return true;
            if (ThemePalette.Get(definition.Key).ToArgb() == argb) return true;
            if (ThemePalette.WasAppliedValue(definition.Key, color)) return true;

            // (6) افتراضية متقاعدة لأي مفتاح آخر (مثل لون تحديد قديم على عمود).
            if (ThemePalette.IsRetiredDefault(definition.Key, color)) return true;
        }

        return false;
    }

    // ═════════════════════════════════════════════════════════════════
    //  ApplyHeader — لشريط العنوان
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// شريط العنوان: خلفية خضراء ونص أبيض موسّط. الخط يبقى كما ضبطه المصمّم
    /// (RULE-N53) حتى لا تتغيّر أحجام العناوين بين الشاشات.
    /// </summary>
    public static void ApplyHeader(Label header)
    {
        if (header == null) return;

        try
        {
            header.BackColor = HeaderBackground;
            header.ForeColor = HeaderForeground;
            header.TextAlign = ContentAlignment.MiddleCenter;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تطبيق ثيم شريط العنوان");
        }
    }
}
