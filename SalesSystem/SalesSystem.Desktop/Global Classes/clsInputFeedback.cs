using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.GlobalClasses
{
    /// <summary>
    /// تغذية بصرية موحّدة لحقول الإدخال: وميض لون قصير يُعاد بعده لون المصمّم + تلميح فوق الحقل.
    /// البيت الواحد لكل تلميح حقل في النظام (<c>RULE-N169</c>): تلميح مشترك واحد لكل حقل، ومؤقّت استعادة
    /// واحد لكل وميض، والتلميح الذي يمرّره المستدعي لا يُتلف أبداً. وعند تدمير العنصر يُنظَّف مدخله
    /// ويُتلف تلميحه المشترك ومؤقّته (لا <c>ObjectDisposedException</c> بعد إغلاق النموذج).
    /// </summary>
    public static class clsInputFeedback
    {
        /// <summary>مدة الوميض قبل استعادة لون المصمّم (مللي ثانية).</summary>
        private const int FlashIntervalMs = 200;

        /// <summary>مدة ظهور التلميح (مللي ثانية).</summary>
        private const int TooltipDurationMs = 2000;

        /// <summary>إزاحة التلميح رأسياً فوق الحقل.</summary>
        private const int TooltipOffsetY = -60;

        /// <summary>
        /// لون وميض الرفض — مالكه الوحيد <see cref="GreenThemeHelper.RejectBackground"/>
        /// في بيت الثيم (RULE-N169/GAP-09)، فلا لون حرفي هنا.
        /// </summary>
        private static Color RejectFlashBack => GreenThemeHelper.RejectBackground;

        /// <summary>تلميح مشترك واحد لكل حقل (يُنشأ هنا ويُتلف هنا فقط).</summary>
        private static readonly Dictionary<Control, ToolTip> SharedToolTips = new();

        /// <summary>
        /// حارس الإغلاق — توصيلة واحدة لكل عنصر عند أول استخدام (مفتاح ضعيف فلا تسريب)،
        /// وعند تدمير العنصر يُنظَّف مدخله فوراً (RULE-N169/RULE-N172).
        /// </summary>
        private static readonly ConditionalWeakTable<Control, object> DisposalHooks = new();

        /// <summary>مؤقّت الاستعادة الحالي لكل حقل — يُوقَف ويُتلف قبل بدء وميض جديد.</summary>
        private static readonly Dictionary<Control, System.Windows.Forms.Timer> RestoreTimers = new();

        /// <summary>لون المصمّم الأصلي لكل حقل أثناء الوميض — يُحفظ مرة واحدة فقط.</summary>
        private static readonly Dictionary<Control, Color> OriginalBackColors = new();

        /// <summary>رفض إدخال: صوت تنبيه + وميض أحمر + تلميح بالسبب.</summary>
        public static void ShowRejectTooltip(Control control, string message, ToolTip? toolTip = null)
        {
            ShowFeedback(control, message, toolTip, RejectFlashBack, true, ToolTipIcon.Warning, clsDialogs.WarningTitle);
        }

        /// <summary>معلومة إرشادية عن الحقل: تلميح بلا وميض وبلا صوت.</summary>
        public static void ShowInfoTooltip(Control control, string message, ToolTip? toolTip = null)
        {
            ShowFeedback(control, message, toolTip, null, false, ToolTipIcon.Info, clsDialogs.InfoTitle);
        }

        /// <summary>تأكيد نجاح إدخال الحقل: تلميح بلا وميض وبلا صوت.</summary>
        public static void ShowSuccessTooltip(Control control, string message, ToolTip? toolTip = null)
        {
            ShowFeedback(control, message, toolTip, null, false, ToolTipIcon.Info, clsDialogs.SuccessTitle);
        }

        /// <summary>الجسم الوحيد لكل أنواع التلميحات — لا نسخ مكرّرة للسلوك.</summary>
        private static void ShowFeedback(
            Control control,
            string message,
            ToolTip? callerToolTip,
            Color? flashColor,
            bool playAlert,
            ToolTipIcon icon,
            string title)
        {
            if (control is null || control.IsDisposed) return;

            HookDisposal(control);
            PruneDisposedEntries();

            if (playAlert) SystemSounds.Exclamation.Play();
            if (flashColor.HasValue) Flash(control, flashColor.Value);

            if (control.IsDisposed) return;

            // تلميح المستدعي لا يُحفظ ولا يُتلف — يُستخدم للعرض فقط.
            ToolTip tip = callerToolTip ?? GetSharedToolTip(control, icon, title);

            try
            {
                tip.Show(message ?? string.Empty, control, control.Width / 2, TooltipOffsetY, TooltipDurationMs);
            }
            catch (Exception ex)
            {
                // التلميح تغذية بصرية فقط: فشله لا يُفشل الإدخال ولا يُظهر رسالة للمستخدم.
                Serilog.Log.Error(ex, "تعذر عرض تلميح الحقل {Control}", control.Name);
            }
        }

        /// <summary>يُعيد التلميح المشترك للحقل بعد مطابقة أيقونته وعنوانه، وينشئه أول مرة.</summary>
        private static ToolTip GetSharedToolTip(Control control, ToolTipIcon icon, string title)
        {
            if (SharedToolTips.TryGetValue(control, out ToolTip? existing) && existing is not null)
            {
                existing.ToolTipIcon = icon;
                existing.ToolTipTitle = title;
                return existing;
            }

            ToolTip created = new()
            {
                IsBalloon = true,
                ToolTipIcon = icon,
                ToolTipTitle = title,
                UseAnimation = true,
                UseFading = true,
            };

            SharedToolTips[control] = created;
            return created;
        }

        /// <summary>يُومض الحقل بلون الرفض ويستعيد لون المصمّم بعد <see cref="FlashIntervalMs"/>.</summary>
        private static void Flash(Control control, Color flashColor)
        {
            if (control.IsDisposed) return;

            // لون المصمّم يُحفظ مرة واحدة حتى لا يتحوّل وميض متكرر إلى اللون الأصلي.
            if (!OriginalBackColors.ContainsKey(control))
            {
                OriginalBackColors[control] = control.BackColor;
            }

            StopRestoreTimer(control);

            control.BackColor = flashColor;

            System.Windows.Forms.Timer timer = new() { Interval = FlashIntervalMs };
            timer.Tick += (_, _) => RestoreColor(control, timer);

            RestoreTimers[control] = timer;
            timer.Start();
        }

        /// <summary>
        /// يستعيد لون المصمّم ويتلف مؤقّته — يُستدعى من المؤقّت نفسه. عنصر مُتلَف لا يُلمس لونه إطلاقاً
        /// وتُنظَّف مدخلاته فقط (RULE-N169/RULE-N172).
        /// </summary>
        private static void RestoreColor(Control control, System.Windows.Forms.Timer timer)
        {
            DisposeTimer(timer);

            if (control.IsDisposed)
            {
                CleanupControl(control);
                return;
            }

            try
            {
                if (RestoreTimers.TryGetValue(control, out System.Windows.Forms.Timer? current) &&
                    ReferenceEquals(current, timer))
                {
                    RestoreTimers.Remove(control);
                }

                if (!OriginalBackColors.TryGetValue(control, out Color original)) return;

                OriginalBackColors.Remove(control);
                control.BackColor = original;
            }
            catch
            {
                // الاستعادة تغذية بصرية فقط: فشلها لا يُفشل الإدخال ولا يُظهر رسالة للمستخدم (RULE-N169).
            }
        }

        /// <summary>يوقف أي وميض جارٍ على الحقل ويتلف مؤقّته قبل بدء وميض جديد (بلا تسريب مؤقّتات).</summary>
        private static void StopRestoreTimer(Control control)
        {
            if (!RestoreTimers.TryGetValue(control, out System.Windows.Forms.Timer? running)) return;

            RestoreTimers.Remove(control);
            DisposeTimer(running);
        }

        /// <summary>يوقف المؤقّت ويتلفه بأمان — لا يسمح لأي استثناء بالخروج (RULE-N169).</summary>
        private static void DisposeTimer(System.Windows.Forms.Timer? timer)
        {
            if (timer is null) return;

            try
            {
                timer.Stop();
                timer.Dispose();
            }
            catch
            {
                // مؤقّت مُتلَف أو سبق إتلافه — نتجاهل بصمت (RULE-N169).
            }
        }

        /// <summary>
        /// توصيلة واحدة فقط لكل عنصر عند أول استخدام: عند تدمير العنصر يُنظَّف مدخله كي لا يبقى
        /// ToolTip حياً بمؤقّته الداخلي يحاول الإخفاء على عنصر مُتلَف (RULE-N169/RULE-N172).
        /// </summary>
        private static void HookDisposal(Control control)
        {
            DisposalHooks.GetValue(control, static key =>
            {
                key.Disposed += OnControlDisposed;
                return new object();
            });
        }

        private static void OnControlDisposed(object? sender, EventArgs e)
        {
            if (sender is Control control) CleanupControl(control);
        }

        /// <summary>
        /// التنظيف الواحد لكل مدخلات عنصر (RULE-N172): يوقف المؤقّت ويحذف المدخلات ويتلف التلميح المشترك
        /// الذي يملكه المساعد فقط — ولا يمسّ تلميح المستدعي، ولا يسمح لأي استثناء بالخروج (RULE-N169).
        /// </summary>
        private static void CleanupControl(Control control)
        {
            try
            {
                if (RestoreTimers.TryGetValue(control, out System.Windows.Forms.Timer? timer))
                {
                    RestoreTimers.Remove(control);
                    DisposeTimer(timer);
                }

                OriginalBackColors.Remove(control);

                if (SharedToolTips.TryGetValue(control, out ToolTip? tip))
                {
                    SharedToolTips.Remove(control);
                    DisposeOwnedToolTip(tip);
                }

                DisposalHooks.Remove(control);
            }
            catch
            {
                // التنظيف تغذية بصرية فقط: لا يسمح لأي استثناء بالخروج من مسار الإغلاق (RULE-N169).
            }
        }

        /// <summary>يُتلف التلميح المشترك الذي يملكه المساعد فقط — RemoveAll ثم Dispose ضمن try/catch.</summary>
        private static void DisposeOwnedToolTip(ToolTip? toolTip)
        {
            if (toolTip is null) return;

            try { toolTip.RemoveAll(); }
            catch { /* تلميح مُتلَف مسبقاً — نتجاهل بصمت (RULE-N169). */ }

            try { toolTip.Dispose(); }
            catch { /* تلميح مُتلَف مسبقاً — نتجاهل بصمت (RULE-N169). */ }
        }

        /// <summary>
        /// يُنظّف مدخلات الحقول المُتلَفة كي لا تتراكم التلميحات والمؤقّتات في الذاكرة — عبر دالة
        /// التنظيف الواحدة نفسها (RULE-N169/RULE-N172).
        /// </summary>
        private static void PruneDisposedEntries()
        {
            List<Control> dead = new();

            foreach (Control key in SharedToolTips.Keys)
            {
                if (key.IsDisposed && !dead.Contains(key)) dead.Add(key);
            }

            foreach (Control key in RestoreTimers.Keys)
            {
                if (key.IsDisposed && !dead.Contains(key)) dead.Add(key);
            }

            foreach (Control key in OriginalBackColors.Keys)
            {
                if (key.IsDisposed && !dead.Contains(key)) dead.Add(key);
            }

            foreach (Control key in dead)
            {
                CleanupControl(key);
            }
        }
    }
}
