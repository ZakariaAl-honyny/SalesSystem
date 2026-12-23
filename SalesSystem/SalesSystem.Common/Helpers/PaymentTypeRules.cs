using SalesSystem.Common.Enums;

namespace SalesSystem.Common.Helpers;

/// <summary>
/// RULE-N169/N172 — البيت الواحد لقواعد أنواع الدفع الثلاثة (TASK-070، تكمّل TASK-069):
/// نقدي = دفع كامل · آجل = صفر · مختلط = جزئي (<c>0 &lt; paid &lt; total</c>).
/// يستهلكه الباك-إند (الكيانات والخدمات) والـMock معاً — ممنوع نسخ القواعد في أي ملف آخر.
/// </summary>
public static class PaymentTypeRules
{
    /// <summary>
    /// هل يتطلب النوع حساب طرف حقيقي (لا «عميل نقدي» الافتراضي)؟
    /// الآجل والمختلط لهما رصيد على الحساب؛ النقدي وحده يُقبل على العميل النقدي.
    /// </summary>
    public static bool RequiresParty(PaymentType type) => type is PaymentType.Credit or PaymentType.Mixed;

    /// <summary>
    /// يحقق من المبلغ المدفوع مقابل نوع الدفع وإجمالي الفاتورة — يعيد نص الرفض العربي
    /// أو <c>null</c> إن كان المبلغ سليماً (نفس قواعد ونصوص الواجهة في TASK-069).
    /// </summary>
    /// <param name="type">نوع الدفع المختار.</param>
    /// <param name="paid">المبلغ المدفوع الآن.</param>
    /// <param name="total">إجمالي الفاتورة (غير سالب).</param>
    /// <param name="isPurchase">صحيح في فاتورة الشراء (رسائل «الشراء» بدل «البيع»).</param>
    public static string? ValidatePaymentAmount(PaymentType type, decimal paid, decimal total, bool isPurchase = false)
    {
        if (!Enum.IsDefined(type))
            return "نوع الدفع غير صالح.";

        if (paid < 0m)
            return "المبلغ المدفوع لا يمكن أن يكون سالباً.";

        // الإجمالي الصافي غير سالب ⇒ فحص الزيادة غير مشروط.
        if (paid > total)
            return "المبلغ المدفوع أكبر من إجمالي الفاتورة.";

        switch (type)
        {
            case PaymentType.Cash:
                if (paid < total)
                    return isPurchase
                        ? "الشراء النقدي يتطلب دفع كامل المبلغ."
                        : "البيع النقدي يتطلب دفع كامل المبلغ.";
                break;

            case PaymentType.Credit:
                if (paid != 0m)
                    return isPurchase
                        ? "الشراء الآجل لا يقبل مبلغاً مدفوعاً؛ استخدم «مختلط» عند دفع جزء."
                        : "البيع الآجل لا يقبل مبلغاً مدفوعاً؛ استخدم «مختلط» عند دفع جزء.";
                break;

            case PaymentType.Mixed:
                if (total <= 0m || paid <= 0m || paid >= total)
                    return "الدفع المختلط يتطلب مبلغاً أكبر من صفر وأقل من إجمالي الفاتورة.";
                break;
        }

        return null;
    }
}
