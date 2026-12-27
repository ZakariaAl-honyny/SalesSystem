using System.Runtime.CompilerServices;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// حماية الإغلاق مع بيانات غير محفوظة (<c>RULE-N169</c>…<c>RULE-N172</c> · <c>RULE-N25</c> — بيت واحد):
/// يوصِّل <see cref="Form.FormClosing"/> لسؤال المستخدم قبل فقدان مدخلات غير محفوظة
/// (X · Alt+F4 · زر إغلاق · Esc) — والحوار افتراضه «لا» (<see cref="clsDialogs.Confirm(string, string)"/>).
/// <para>
/// <b>قواعد ملزمة:</b> توصيل مرة واحدة لكل نموذج (<see cref="ConditionalWeakTable{TKey, TValue}"/> —
/// فلا سؤال مزدوج) · لا حوار عند إغلاق النظام/التطبيق (<see cref="CloseReason.WindowsShutDown"/> ·
/// <see cref="CloseReason.ApplicationExitCall"/>) · فشل تقييم الشرط يُسجَّل مرة واحدة في Serilog
/// ولا يحجب الإغلاق (فشل-open — <c>RULE-N116a</c>).
/// </para>
/// </summary>
public static class UnsavedChangesHelper
{
    /// <summary>عنوان حوار الإغلاق الافتراضي.</summary>
    public const string DefaultTitle = "تأكيد الإغلاق";

    /// <summary>نص سؤال الإغلاق الافتراضي.</summary>
    public const string DefaultMessage = "سيتم إغلاق الشاشة وفقدان البيانات غير المحفوظة. هل تريد المتابعة؟";

    /// <summary>النماذج الموصَّلة فعلاً — توصيل واحد لكل نموذج (نظير <c>RequiredFieldHelper</c>/<c>KeyboardHelper</c>).</summary>
    private static readonly ConditionalWeakTable<Form, object> Attached = new();

    /// <summary>
    /// يوصِّل <see cref="Form.FormClosing"/>: يُسأل عند تحقق <paramref name="hasUnsavedChanges"/> فقط،
    /// و«لا» تُلغي الإغلاق (افتراضي الحوار «لا» فلا يُفقد العمل بضغطة Enter عابرة).
    /// التوصيل مرة واحدة لكل نموذج؛ ولا حوار عند إغلاق النظام/التطبيق؛ وأي خطأ في تقييم الشرط
    /// يُسجَّل في Serilog ولا يحجب الإغلاق (فشل-open فلا تتجمّد الشاشة).
    /// </summary>
    public static void Attach(Form form, Func<bool> hasUnsavedChanges, string? message = null, string? title = null)
    {
        if (form is null) return;
        if (!Attached.TryAdd(form, new object())) return;   // توصيل مرة واحدة — لا سؤال مزدوج

        form.FormClosing += (_, e) =>
        {
            if (e.Cancel) return;

            // إغلاق النظام/التطبيق لا يُسأل عنه المستخدم (لا إجراء يملكه).
            if (e.CloseReason is CloseReason.WindowsShutDown or CloseReason.ApplicationExitCall) return;

            bool unsaved;
            try
            {
                unsaved = hasUnsavedChanges();
            }
            catch (Exception ex)
            {
                // تسجيل مرة واحدة في الطبقة التي تمسكه (RULE-N116a) — ولا تفاصيل للمستخدم.
                Serilog.Log.Warning(ex, "فشل تقييم حالة البيانات غير المحفوظة عند إغلاق النموذج {Form}", form.Name);
                unsaved = false;   // فشل-open: لا نحجب الإغلاق عند خطأ في تقييم الشرط
            }

            if (!unsaved) return;

            if (!clsDialogs.Confirm(message ?? DefaultMessage, title ?? DefaultTitle))
                e.Cancel = true;
        };
    }
}
