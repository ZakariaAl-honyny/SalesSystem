// -----------------------------------------------------------------------------
// ButtonAutoSizeHelper.cs — تقليص/توسيع كل زر على قد نصّه بلا قطع ولا قصّ
//                            (RULE-N169…RULE-N172 · RULE-N192)
//
// البيت الواحد لحجم الأزرار — لكل أزرار النظام (RULE-N169…RULE-N172 · RULE-N192):
// كل القيم من ButtonLayoutOptions وحدها، والأزرار تُقاس بنفس الخط الذي سيُعرض به
// النص (TextRenderer + SingleLine + NoPrefix).
//
// ما تفعله:
//   1) أول فحص في Fit: الزر Dock = Top/Bottom/Fill يُترك **بالكامل** كما هو — بلا ضبط
//      خط ولا حشوة ولا ربط TextChanged (حاويته تحدد مقاسه).
//   2) Fit: تضبط الخط (Tahoma 10 Bold فقط إن اختلف) + الحشوة الأفقية.
//   3) الزر ذو الموضع المطلق (Dock = None): تستخدم **نفس خصائص AutoSize المُعلنة في
//      المصمّم** (MinimumSize/MaximumSize بارتفاع ثابت 35 · AutoSizeMode = GrowAndShrink ·
//      AutoSize = true) — فيقيس WinForms النص والحشوة بنفسه وقت التصميم ووقت التشغيل
//      ⇒ تطابق تام بلا حساب عرض يدوي ولا تحريك Left.
//   4) الزر المثبّت Dock = Left/Right: يُصفَّر أي حدّ سابق (MinimumSize/MaximumSize)
//      ثم يُغيَّر عرضه فقط (الارتفاع والـDock كما هما) لأن الحاوية تحدد الباقي —
//      عبر TextRenderer.MeasureText + الحشوة + هامش الأمان.
//   5) تربط TextChanged مرة واحدة فقط لكل زر (ConditionalWeakTable — بلا اشتراكات
//      مكرّرة) لإعادة الحساب عند تبديل نص الزر وقت التشغيل (أزرار الوضع/التصفية).
//
// ما لا تفعله:
//   • لا تلمس الألوان ولا FlatStyle ولا Margin ولا الأحداث ولا Tag.
//   • لا تُنشئ أي عنصر ولا تحذف أي زر — فقط تقيس وتضبط المقاس.
//   • لا تُطلق استثناءً أبداً (RULE-N205): أي فشل يُسجَّل في Serilog فقط.
// -----------------------------------------------------------------------------

using System.Drawing;
using System.Runtime.CompilerServices;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لتقليص/توسيع الأزرار على قد نصّها لكل أزرار النظام
/// (<c>RULE-N169</c>…<c>RULE-N172</c> · <c>RULE-N192</c>) — يقرأ قيمه الحيّة من
/// <see cref="ButtonLayoutOptions"/>.
/// <para>
/// يُستهلك مركزيًا من <see cref="GreenThemeHelper"/> (كل زر في شجرة الشاشة)، ومن
/// <see cref="ReportUiStandardizer"/> (أزرار الإجراءات)، ومن <see cref="FilterPanelHelper"/>
/// (زر التصفية المنشأ وقت التشغيل) — لا تعميم يدوي في أي شاشة.
/// </para>
/// </summary>
public static class ButtonAutoSizeHelper
{
    /// <summary>الأزرار المُوصَّلة بـTextChanged — يمنع الاشتراك المكرّر بلا تلويث <c>Tag</c>.</summary>
    private static readonly ConditionalWeakTable<Button, object> TextChangedWired = new();

    /// <summary>قيمة علامة بسيطة داخل الجدول الضعيف.</summary>
    private static readonly object WiredMarker = new();

    // ═════════════════════════════════════════════════════════════════
    //  المدخلات
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يضبط زراً واحداً على قد نصّه: الخط + الحشوة، ثم إما خصائص <c>AutoSize</c> نفسها
    /// المُعلنة في المصمّم (Dock = None) أو العرض المحسوب (Dock = Left/Right)، مع توصيل
    /// <c>TextChanged</c> مرة واحدة فقط. الزر Dock = Top/Bottom/Fill يُترك بالكامل كما هو.
    /// </summary>
    public static void Fit(Button? button)
    {
        try
        {
            if (button is null || button.IsDisposed) return;

            // (1) الأزرار المثبّتة Top/Bottom/Fill: تُترك بالكامل كما هي — بلا خط ولا حشوة
            //     ولا ربط TextChanged (حاويتها تحدد مقاسها).
            var dock = button.Dock;
            if (dock is DockStyle.Top or DockStyle.Bottom or DockStyle.Fill)
                return;

            // (2) الخط من الخيارات — لا يُعاد إنشاؤه إن كان مطابقاً.
            var font = EnsureFont(button);

            // (3) الحشوة الأفقية لكل جانب (تُترك بلا تعديل إن كانت مطابقة).
            int horizontalPadding = ButtonLayoutOptions.HorizontalPadding;
            var padding = new Padding(horizontalPadding, 0, horizontalPadding, 0);
            if (!button.Padding.Equals(padding))
                button.Padding = padding;

            if (dock is DockStyle.Left or DockStyle.Right)
            {
                // (4) المثبّت جانبياً: العرض فقط يُحسب يدوياً، والارتفاع والـDock كما هما.
                //     يُصفَّر أي حدّ سابق (ThemeHelper.ApplyButtonStyle يضع MinimumSize 100x35)
                //     حتى لا يقاوم العرض المحسوب عند تبديل نص الزر.
                if (button.MinimumSize != Size.Empty) button.MinimumSize = Size.Empty;
                if (button.MaximumSize != Size.Empty) button.MaximumSize = Size.Empty;
                if (button.AutoSize) button.AutoSize = false;
                button.Width = MeasureRequiredWidth(button, font, horizontalPadding);
                WireTextChanged(button);
                return;
            }

            // (5) الموضع المطلق (Dock = None): نفس خصائص AutoSize المُعلنة في المصمّم.
            //     Size(0, height) = قيد الارتفاع فقط (الصفر يعني بلا قيد عرض في الحدّين).
            //     فيقيس WinForms النص والحشوة بنفسه وقت التصميم ووقت التشغيل ⇒ تطابق تام.
            var heightOnly = new Size(0, ButtonLayoutOptions.Height);
            if (button.MinimumSize != heightOnly) button.MinimumSize = heightOnly;
            if (button.MaximumSize != heightOnly) button.MaximumSize = heightOnly;
            if (button.AutoSizeMode != AutoSizeMode.GrowAndShrink) button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            if (!button.AutoSize) button.AutoSize = true;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر ضبط مقاس الزر: {Button}", button?.Name);
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  مساعِدات داخلية
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يُعيد خط الزر الحالي إن طابق خيارات الحجم (العائلة + المقاس + النمط)، وإلا ينشئ
    /// خطاً جديداً من <see cref="ButtonLayoutOptions"/> ويسنده للزر.
    /// </summary>
    private static Font EnsureFont(Button button)
    {
        var current = button.Font;
        string family = ButtonLayoutOptions.FontFamilyName;
        float size = ButtonLayoutOptions.FontSize;
        var style = ButtonLayoutOptions.FontStyle;

        if (current is not null
            && string.Equals(current.FontFamily.Name, family, StringComparison.OrdinalIgnoreCase)
            && Math.Abs(current.SizeInPoints - size) < 0.01f
            && current.Style == style)
        {
            return current;
        }

        var font = new Font(family, size, style);
        button.Font = font;
        return font;
    }

    /// <summary>
    /// العرض المطلوب للأزرار المثبّتة جانبياً: النص المقيس بنفس خط العرض (سطر واحد وبلا
    /// معالجة لـ&amp;) + الحشوة الأفقية + هامش الأمان.
    /// </summary>
    private static int MeasureRequiredWidth(Button button, Font font, int horizontalPadding)
    {
        var text = button.Text ?? string.Empty;
        var measured = TextRenderer.MeasureText(
            text,
            font,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        return measured.Width + (horizontalPadding * 2) + ButtonLayoutOptions.SafetyWidth;
    }

    /// <summary>يوصّل <c>TextChanged</c> مرة واحدة فقط لكل زر (ConditionalWeakTable).</summary>
    private static void WireTextChanged(Button button)
    {
        if (TextChangedWired.TryGetValue(button, out _)) return;

        TextChangedWired.Add(button, WiredMarker);
        button.TextChanged += OnButtonTextChanged;
    }

    /// <summary>عند تغيّر نص الزر وقت التشغيل (تبديل نص أزرار الوضع/التصفية) يُعاد الحساب.</summary>
    private static void OnButtonTextChanged(object? sender, EventArgs e)
    {
        if (sender is Button button && !button.IsDisposed)
            Fit(button);
    }
}
