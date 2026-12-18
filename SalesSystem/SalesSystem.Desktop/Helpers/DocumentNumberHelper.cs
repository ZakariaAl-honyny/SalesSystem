using System.Globalization;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لسلوك حقل «رقم المستند» في شاشات المستندات (D-08 · <c>RULE-N169</c>…<c>RULE-N172</c>):
/// تحميل الرقم التالي بلا استهلاك عند «جديد» · ضبط قابلية التعديل حسب الوضع (جديد = قابل للتعديل ·
/// محفوظ/عرض = للقراءة فقط) · عرض الرقم المخزَّن · تحويل النص إلى عدد صحيح أكبر من الصفر برسالة عربية.
/// <para>
/// لا رسالة ولا استثناء يظهر للمستخدم من هنا: أي فشل قراءة يُسجَّل ويُترك الحقل فارغاً،
/// والتحقق من الصحة يعيد رسالة عربية موحّدة تعرضها الشاشة عبر <c>clsDialogs</c>.
/// </para>
/// </summary>
public static class DocumentNumberHelper
{
    /// <summary>
    /// رسالة رفض الرقم غير الصحيح أو الأقل من 1 — نص واحد لكل الشاشات والمحاكاة،
    /// مطابق حرفياً لرسالة BLL في <c>DocumentSequenceService.ReserveAsync</c>.
    /// </summary>
    public const string InvalidNumberMessage = "رقم المستند يجب أن يكون أكبر من الصفر";

    /// <summary>
    /// يضبط قابلية تعديل حقل الرقم حسب الوضع: جديد ⇒ قابل للتعديل (أبيض + داخل السلسلة)،
    /// محفوظ/عرض ⇒ للقراءة فقط (رمادي + خارج سلسلة <c>Tab</c>).
    /// </summary>
    public static void SetEditable(TextBox target, bool editable)
    {
        if (target is null) return;

        target.ReadOnly = !editable;
        target.TabStop = editable;
        target.BackColor = editable
            ? ThemePalette.Get(ThemePalette.GridCellBackgroundColor)
            : GreenThemeHelper.DisabledBack;
        target.ForeColor = editable
            ? ThemePalette.Get(ThemePalette.GridCellTextColor)
            : GreenThemeHelper.DisabledFore;
    }

    /// <summary>يعرض رقماً محفوظاً (عدد صحيح) للقراءة فقط — يُستهلك عند فتح مستند قائم.</summary>
    public static void ShowStored(TextBox target, int number)
    {
        if (target is null) return;
        SetEditable(target, false);
        target.Text = number.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>يعرض رقماً محفوظاً نصياً (كـ<c>AdjustmentNo</c>) للقراءة فقط.</summary>
    public static void ShowStored(TextBox target, string? number)
    {
        if (target is null) return;
        SetEditable(target, false);
        target.Text = number ?? string.Empty;
    }

    /// <summary>
    /// يقرأ الرقم التالي للمفتاح المطلوب بلا استهلاك (<c>PeekNextAsync</c>) ويكتبه في الحقل.
    /// آمن عند الفشل: لا يرمي استثناءً للشاشة، ويترك الحقل فارغاً عند تعذّر القراءة.
    /// </summary>
    public static async Task LoadNextAsync(
        TextBox target,
        IDocumentSequenceDesktopService sequences,
        string documentKey,
        CancellationToken ct = default)
    {
        if (target is null || target.IsDisposed || sequences is null) return;

        Form? form = target.FindForm();
        Cursor? previousCursor = form?.Cursor;
        if (form is not null && !form.IsDisposed) form.Cursor = Cursors.WaitCursor;

        // لقطة النص قبل الانتظار: إن كتب المستخدم شيئاً أثناء القراءة لا يُدهس إدخاله.
        string initialText = target.Text;

        try
        {
            Result<int> result = await sequences.GetNextNumberAsync(documentKey, ct);
            if (target.IsDisposed) return;
            if (!string.Equals(target.Text, initialText, StringComparison.Ordinal)) return;

            target.Text = result.IsSuccess && result.Value > 0
                ? result.Value.ToString(CultureInfo.InvariantCulture)
                : string.Empty;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحميل الرقم التالي للمستند {DocumentKey}", documentKey);
            if (!target.IsDisposed && string.Equals(target.Text, initialText, StringComparison.Ordinal))
                target.Text = string.Empty;
        }
        finally
        {
            if (form is not null && !form.IsDisposed)
                form.Cursor = previousCursor ?? Cursors.Default;
        }
    }

    /// <summary>
    /// يحوّل نص الحقل إلى عدد صحيح أكبر من الصفر؛ عند الرفض يعيد <c>false</c>
    /// مع الرسالة العربية الموحّدة <see cref="InvalidNumberMessage"/>.
    /// </summary>
    public static bool TryGetNumber(TextBox target, out int number, out string errorMessage)
    {
        number = 0;
        errorMessage = string.Empty;

        string text = target?.Text?.Trim() ?? string.Empty;
        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) || parsed <= 0)
        {
            errorMessage = InvalidNumberMessage;
            return false;
        }

        number = parsed;
        return true;
    }
}
