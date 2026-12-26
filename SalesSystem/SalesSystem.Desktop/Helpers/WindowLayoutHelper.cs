// -----------------------------------------------------------------------------
// WindowLayoutHelper.cs — تطبيق موحّد لإطار النافذة وتوسيط عمود المحتوى (§2.49 · RULE-N247…N249)
//
// الخيار 1 المعتمد من المالك (2026-12-23): مصدر واحد لسلوك الإطار والتوسيط لكل النماذج،
// بلا لمس أي شاشة ولا أي *.Designer.cs. يُستدعى مرة واحدة من GreenThemeHelper.Apply(Form)
// (البيت الذي ينتهي به كل نموذج في ApplyUiTheme — RULE-N50).
//
// ماذا يفعل:
//   (أ) إطار النافذة: FormBorderStyle + MaximizeBox + MinimizeBox من WindowLayoutOptions
//       (القيم نفسها التي يحملها الـ72 مصمّماً اليوم — RULE-N140: التشغيل = المصمّم).
//   (ب) توسيط عمود المحتوى: حاوية الجذر tlpRoot (TableLayoutPanel) يحمل صفاً واحداً
//       وثلاثة أعمدة (نسبة | عمود المحتوى بعرضه المحفوظ Absolute | نسبة)، و pnlContent
//       في الخلية (1,0). يُقرأ العرض المحفوظ من العمود الأوسط نفسه قبل التعديل، فإعادة
//       النداء (بعد تغيير الثيم مثلاً) لا تفقد العرض الأصلي ⇒ الدالة idempotent.
//
// قواعد ملزمة:
//   • لا تُنشئ أي عنصر وقت التشغيل: العناصر تُعلَن في المصمّم (RULE-N145)، وإن غابت عن
//     النموذج نخرج بهدوء بعد تطبيق الإطار وحده.
//   • لا ألوان ولا نصوص ولا أحداث ولا لمس لأي عنصر داخل pnlContent (RULE-N249).
//   • try/catch واحدة عند حدّ الخطأ تُسجّل ولا تُسقط الشاشة (RULE-N205).
//   • كل القيم من WindowLayoutOptions وحدها — لا رقم/اسم حرفي هنا (RULE-N192).
// -----------------------------------------------------------------------------

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لتطبيق إطار النافذة وتوسيط عمود المحتوى (§2.49 · RULE-N247…N249) — يُستهلك من
/// <see cref="GreenThemeHelper.Apply(Form)"/> فقط، ويقرأ قيمه الحيّة من
/// <see cref="WindowLayoutOptions"/>.
/// </summary>
public static class WindowLayoutHelper
{
    /// <summary>
    /// يطبّق إطار النافذة من <see cref="WindowLayoutOptions"/> ثم يوسّط عمود المحتوى إن وُجدت
    /// الحاويتان المُعلنتان في المصمّم (<c>tlpRoot</c> / <c>pnlContent</c>).
    /// آمنة للاستدعاء المتكرر (idempotent) ولا تُسقط الشاشة عند أي خطأ.
    /// </summary>
    public static void Apply(Form? form)
    {
        try
        {
            if (form is null || form.IsDisposed || WindowLayoutOptions.IsExcluded(form))
                return;

            // (أ) إطار النافذة — نفس القيم الحالية لكل النماذج (§2.49 · RULE-N247).
            form.FormBorderStyle = WindowLayoutOptions.BorderStyle;
            form.MaximizeBox = WindowLayoutOptions.MaximizeBox;
            form.MinimizeBox = WindowLayoutOptions.MinimizeBox;

            if (!WindowLayoutOptions.CenterContent)
                return;

            // (ب) توسيط عمود المحتوى (§2.49 · RULE-N248): العناصر المُعلنة في المصمّم فقط،
            //     فإن غابت واحدة منهما لا نُنشئ شيئاً ونخرج بهدوء (الخيار 1).
            var root = FindDirectChild<TableLayoutPanel>(form, WindowLayoutOptions.RootControlName);
            if (root is null) return;

            var content = FindDirectChild<Panel>(root, WindowLayoutOptions.ContentControlName);
            if (content is null) return;

            CenterContent(form, root, content);
        }
        catch (Exception ex)
        {
            // حدّ الخطأ الواحد: لا نُفشل فتح الشاشة بسبب التخطيط — نُسجّل فقط (RULE-N205).
            Serilog.Log.Error(ex, "تعذر تطبيق إطار النافذة وتوسيط عمود المحتوى");
        }
    }

    /// <summary>يبحث عن ابن مباشر بالنوع والاسم (غير حساس لحالة الأحرف) — بلا بحث متداخل.</summary>
    private static T? FindDirectChild<T>(Control parent, string name) where T : Control
    {
        if (string.IsNullOrWhiteSpace(name)) return null;

        foreach (Control child in parent.Controls)
        {
            if (child is T typed && string.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase))
                return typed;
        }

        return null;
    }

    /// <summary>
    /// يطبّع شبكة الجذر إلى ثلاثة أعمدة (نسبة | عمود المحتوى بعرضه الأصلي | نسبة) وصف واحد،
    /// ويضع المحتوى في الخلية (1,0) — بلا تغيير مرئي عند أول نداء، وبلا فقد العرض عند إعادته.
    /// </summary>
    private static void CenterContent(Form form, TableLayoutPanel root, Panel content)
    {
        float outerPercent = WindowLayoutOptions.OuterColumnPercent;

        // يُقرأ العرض المحفوظ **قبل** أي تعديل حتى لا تفقد إعادة النداء العرض الأصلي.
        float contentWidth = ResolveContentWidth(form, root, content);

        root.SuspendLayout();
        content.SuspendLayout();
        try
        {
            // تطبيع بلا تغيير مرئي.
            root.Dock = DockStyle.Fill;
            root.Margin = Padding.Empty;
            root.Padding = Padding.Empty;
            content.Dock = DockStyle.Fill;
            content.Margin = Padding.Empty;
            content.Padding = Padding.Empty;

            // ── الأعمدة الثلاثة ──
            if (root.ColumnCount != 3 || root.ColumnStyles.Count != 3)
            {
                // إعادة البناء (أوضح مساراً من تعديل أنماط ناقصة/زائدة).
                root.ColumnStyles.Clear();
                root.ColumnCount = 3;
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, outerPercent));
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, contentWidth));
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, outerPercent));
            }
            else
            {
                // تحديث الأنماط القائمة في مكانها (بلا استبدال كائناتها).
                root.ColumnStyles[0].SizeType = SizeType.Percent;
                root.ColumnStyles[0].Width = outerPercent;
                root.ColumnStyles[1].SizeType = SizeType.Absolute;
                root.ColumnStyles[1].Width = contentWidth;
                root.ColumnStyles[2].SizeType = SizeType.Percent;
                root.ColumnStyles[2].Width = outerPercent;
            }

            // ── الصف الواحد (100%) ──
            if (root.RowCount != 1 || root.RowStyles.Count != 1)
            {
                root.RowStyles.Clear();
                root.RowCount = 1;
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            else
            {
                root.RowStyles[0].SizeType = SizeType.Percent;
                root.RowStyles[0].Height = 100F;
            }

            // ── المحتوى في الخلية الوسطى (1,0) ──
            var position = root.GetCellPosition(content);
            if (position.Column != 1 || position.Row != 0)
                root.SetCellPosition(content, new TableLayoutPanelCellPosition(1, 0));
        }
        finally
        {
            content.ResumeLayout(false);
            root.ResumeLayout(false);
            content.PerformLayout();
            root.PerformLayout();
        }
    }

    /// <summary>
    /// العرض المحفوظ لعمود المحتوى (العمود الأوسط <c>Absolute</c>) — يُقرأ من
    /// <c>ColumnStyles[1].Width</c> قبل التعديل؛ وإن كان غير صالح (غير مطلق أو ≤ 0):
    /// عند فتح الشاشة مكبّرة (<c>Maximized</c> بسبب توريث MDI من شاشة سابقة)، يُستخدم
    /// <c>RestoreBounds.Width</c> مطروحاً منه عرض الإطار (أو <c>MinimumSize.Width</c>)
    /// حتى لا يتمدد المحتوى بعرض الشاشة الكاملة (<c>L-19</c>)؛ وإلا <c>form.ClientSize.Width</c> ثم عرض الجذر ثم 1.
    /// </summary>
    private static float ResolveContentWidth(Form form, TableLayoutPanel root, Panel content)
    {
        if (root.ColumnStyles.Count >= 2
            && root.ColumnStyles[1] is { } middle
            && middle.SizeType == SizeType.Absolute
            && middle.Width > 0F)
        {
            return middle.Width;
        }

        if (form.WindowState == FormWindowState.Maximized)
        {
            int frameWidth = Math.Max(0, form.Width - form.ClientSize.Width);

            if (form.RestoreBounds.Width > frameWidth)
                return form.RestoreBounds.Width - frameWidth;

            if (form.MinimumSize.Width > frameWidth)
                return form.MinimumSize.Width - frameWidth;

            if (content.MaximumSize.Width > 0)
                return content.MaximumSize.Width;
        }

        if (form.ClientSize.Width > 0) return form.ClientSize.Width;
        if (root.Width > 0) return root.Width;
        return 1F;
    }
}
