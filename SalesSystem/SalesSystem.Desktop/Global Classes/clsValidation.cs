using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SalesSystem.Desktop.GlobalClasses
{
    /// <summary>
    /// التحقق النصي المشترك — البيت الواحد لكل قواعد تحقق تستخدمها الشاشات (<c>RULE-N169</c>).
    /// كل الدوال آمنة مع <c>null</c> ولا ترمي استثناءً.
    /// </summary>
    public static class clsValidation
    {
        /// <summary>
        /// الحد الأدنى لطول كلمة المرور في النظام (قرار المالك 2026-12-26: نظام مكتبي محلي — خانة واحدة فأكثر).
        /// البيت الواحد للرقم: تستهلكه خدمة المصادقة الوهمية وشاشة تغيير كلمة المرور معاً،
        /// فلا يُكتب الرقم حرفياً في أي منهما (<c>RULE-N172</c>).
        /// </summary>
        public const int PasswordMinLength = 1;

        /// <summary>نمط البريد الإلكتروني المعتمد في النظام.</summary>
        private static readonly Regex EmailRegex = new(
            @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$",
            RegexOptions.Compiled);

        /// <summary>هاتف: 7 إلى 15 رقماً مع علامة + اختيارية في البداية.</summary>
        private static readonly Regex PhoneRegex = new(@"^\+?\d{7,15}$", RegexOptions.Compiled);

        /// <summary>محارف تنسيق الهاتف التي تُتجاهل قبل المطابقة: المسافات والشرطات والأقواس.</summary>
        private static readonly Regex PhoneNoiseCharsRegex = new(@"[\s\-()]", RegexOptions.Compiled);

        /// <summary>أرقام فقط بلا إشارة أو فاصل.</summary>
        private static readonly Regex DigitsRegex = new(@"^\d+$", RegexOptions.Compiled);

        /// <summary>يتحقق من صحة صيغة البريد الإلكتروني — <c>false</c> للنص الفارغ.</summary>
        public static bool ValidateEmail(string? emailAddress)
        {
            if (string.IsNullOrWhiteSpace(emailAddress)) return false;

            return EmailRegex.IsMatch(emailAddress.Trim());
        }

        /// <summary>هل النص غير فارغ (بعد تجاهل المسافات)؟ — للحقول الإلزامية.</summary>
        public static bool IsRequired(string? value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>هل النص أرقام صحيحة فقط (بلا إشارة أو نقطة عشرية)؟</summary>
        public static bool IsDigits(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;

            return DigitsRegex.IsMatch(value.Trim());
        }

        /// <summary>
        /// هل النص رقم هاتف صالح (7 إلى 15 رقماً مع <c>+</c> اختيارية في البداية)؟
        /// يتسامح مع التنسيق الشائع فيُتجاهل قبل المطابقة: المسافات والشرطات والأقواس
        /// (مثل: <c>050 123 4567</c> · <c>01-234567</c> · <c>+967 50 123 4567</c> · <c>(01) 234-567</c>).
        /// </summary>
        public static bool IsPhone(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;

            string normalized = PhoneNoiseCharsRegex.Replace(value.Trim(), string.Empty);
            return PhoneRegex.IsMatch(normalized);
        }

        /// <summary>هل النص قيمة عشرية موجبة (أكبر من صفر)؟ — للمبالغ والكميات.</summary>
        public static bool IsPositiveDecimal(string? value)
        {
            return TryParseDecimal(value, out decimal parsed) && parsed > 0m;
        }

        /// <summary>يقرأ قيمة عشرية من النص بثقافة ثابتة — <c>false</c> للنص الفارغ أو غير الرقمي.</summary>
        public static bool TryParseDecimal(string? value, out decimal result)
            => clsFormat.TryParseMoney(value, out result);

        /// <summary>
        /// نص الرفض العربي الوحيد لنطاق تاريخ معكوس — تستهلكه كل شاشة تصفية بمدى تاريخي،
        /// فلا يُكتب النص في شاشة ولا في خدمة (<c>RULE-N169</c>).
        /// </summary>
        public const string DateRangeErrorMessage = "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.";

        /// <summary>
        /// هل نطاق التاريخ صالح؟ يُقارن الجزء اليومي وحده (<c>.Date</c>)، فيوم واحد (<c>from == to</c>) نطاق صالح،
        /// والمعكوس (<c>from &gt; to</c>) مرفوض — وهو نفس حكم الواجهات الخلفية.
        /// </summary>
        public static bool IsDateRangeValid(DateTime from, DateTime to)
            => from.Date <= to.Date;

        /// <summary>آخر لحظة في اليوم المحدد — الحد الأعلى الشامل لأي مدى زمني (لا يُسقط اليوم الأخير ولا ثانيته). ويحمي <see cref="DateTime.MaxValue"/> من Overflow بنفس نمط <c>ReportDateRange.EndExclusive</c>.</summary>
        public static DateTime EndOfDay(DateTime date)
            => date.Date >= DateTime.MaxValue.Date ? DateTime.MaxValue : date.Date.AddDays(1).AddTicks(-1);
    }
}
