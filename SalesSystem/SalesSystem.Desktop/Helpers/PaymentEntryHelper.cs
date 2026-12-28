using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Enums;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقواعد أنواع الدفع الثلاثة (نقدي · آجل · مختلط) واختيار العميل للبيع الآجل/المختلط
/// (<c>RULE-N169</c>…<c>RULE-N172</c> · <c>TASK-069</c>):
/// التسمية · التلميح · التحويل التلقائي عند تعديل المبلغ المدفوع · التحقق من المبلغ · فتح منتقي العميل.
/// <para>
/// لا ألوان ولا وصول لقاعدة البيانات ولا منطق مالي: هذا الـHelper يُعيد نصوصاً وقرارات فقط،
/// وتستهلكه شاشات البيع وPOS والشراء من مكان واحد بلا نسخ (<c>RULE-N172</c>).
/// </para>
/// </summary>
public static class PaymentEntryHelper
{
    /// <summary>
    /// هل نوع الدفع يتطلب طرفاً حقيقياً (عميل/مورد) مسجَّلاً على الحساب؟
    /// (<c>Credit</c> أو <c>Mixed</c> فقط — <c>Cash</c> لا يتطلب).
    /// تفويض للبيت الواحد <see cref="PaymentTypeRules.RequiresParty"/> في <c>SalesSystem.Common.Helpers</c>
    /// (<c>RULE-N169</c>…<c>RULE-N172</c> — لا نسخة ثانية من القاعدة).
    /// </summary>
    public static bool RequiresParty(PaymentType type)
        => PaymentTypeRules.RequiresParty((SalesSystem.Common.Enums.PaymentType)(byte)type);

    /// <summary>التسمية العربية لنوع الدفع (نقدي · آجل · مختلط).</summary>
    public static string Label(PaymentType type) => type switch
    {
        PaymentType.Cash => "نقدي",
        PaymentType.Credit => "آجل",
        PaymentType.Mixed => "مختلط",
        _ => type.ToString()
    };

    /// <summary>
    /// التلميح التوضيحي لنوع الدفع — نص عربي واحد يشرح أثر الاختيار على المبلغ المدفوع.
    /// </summary>
    /// <param name="type">نوع الدفع.</param>
    /// <param name="isPurchase">صحيح في شاشة الشراء (الطرف مورد لا عميل).</param>
    public static string HintText(PaymentType type, bool isPurchase = false)
    {
        string party = isPurchase ? "المورد" : "العميل";

        return type switch
        {
            PaymentType.Cash => "دفع كامل المبلغ الآن.",
            PaymentType.Credit => $"بدون دفع الآن — كامل المبلغ على حساب {party}.",
            PaymentType.Mixed => $"دفع جزء نقداً الآن — الباقي على حساب {party}.",
            _ => string.Empty
        };
    }

    /// <summary>
    /// قرار نوع الدفع بعد تعديل المبلغ المدفوع: «آجل» + مبلغ جزئي ⇒ «مختلط»،
    /// و«آجل» + كامل المبلغ ⇒ «نقدي»؛ ولا تحويل تلقائياً من «نقدي» أو «مختلط» (قرار المستخدم يُحترم).
    /// </summary>
    public static PaymentType ResolveAfterPaidEdit(PaymentType current, decimal paid, decimal total)
    {
        if (current != PaymentType.Credit || paid <= 0m || total <= 0m)
            return current;

        return paid >= total ? PaymentType.Cash : PaymentType.Mixed;
    }

    /// <summary>
    /// رسالة التنبيه عند تحويل نوع الدفع تلقائياً بعد إدخال مبلغ مدفوع — نص فارغ إن لم يحدث تحويل.
    /// </summary>
    /// <param name="newType">نوع الدفع بعد التحويل.</param>
    /// <param name="isPurchase">صحيح في شاشة الشراء (الطرف مورد لا عميل).</param>
    public static string ConversionMessage(PaymentType newType, bool isPurchase = false)
    {
        string party = isPurchase ? "المورد" : "العميل";

        return newType switch
        {
            PaymentType.Mixed =>
                $"تم تحويل نوع الدفع إلى «مختلط» لأنك أدخلت مبلغاً مدفوعاً جزئياً. الباقي سيُسجَّل على حساب {party}.",
            PaymentType.Cash =>
                "تم تحويل نوع الدفع إلى «نقدي» لأنك أدخلت كامل المبلغ.",
            _ => string.Empty
        };
    }

    /// <summary>
    /// التحقق من المبلغ المدفوع مقابل نوع الدفع وإجمالي الفاتورة — يعيد نص الرفض العربي
    /// أو <c>null</c> إن كان المبلغ سليماً (تكافؤ مع الرفض الذي يطبّقه الباك-إند).
    /// تفويض للبيت الواحد <see cref="PaymentTypeRules.ValidatePaymentAmount"/> في <c>SalesSystem.Common.Helpers</c>
    /// (<c>RULE-N169</c>…<c>RULE-N172</c>): القاعدة والنصوص مصدرها واحد مع الباك-إند،
    /// والنوع غير الصالح يُرفض هناك بنص «نوع الدفع غير صالح.» بدل المرور صامتاً.
    /// </summary>
    /// <param name="type">نوع الدفع المختار.</param>
    /// <param name="paid">المبلغ المدفوع الآن.</param>
    /// <param name="total">إجمالي الفاتورة.</param>
    /// <param name="isPurchase">صحيح في شاشة الشراء (رسائل «الشراء» بدل «البيع»).</param>
    public static string? ValidatePaymentAmount(PaymentType type, decimal paid, decimal total, bool isPurchase = false)
        => PaymentTypeRules.ValidatePaymentAmount(
            (SalesSystem.Common.Enums.PaymentType)(byte)type, paid, total, isPurchase);

    /// <summary>
    /// هل الاسم هو اسم «عميل نقدي» الافتراضي (مطابقة تامة بعد <c>Trim</c>)؛
    /// مصدر واحد يُستهلك في <see cref="HasRealCustomer"/> وفي منتقي العميل بلا تكرار (<c>RULE-N172</c>).
    /// </summary>
    public static bool IsCashCustomerName(string? name)
        => string.Equals(name?.Trim(), DocumentTextHelper.CashCustomerName, StringComparison.Ordinal);

    /// <summary>
    /// هل يوجد عميل حقيقي مختار (لا «عميل نقدي» ولا فراغ)؟
    /// الحكم مستقل عن عنصر واجهة بعينه: يأخذ معرّف العميل واسمه المخزّنين في الشاشة
    /// (شاشة الفاتورة تحفظهما في <c>_selectedCustomerId</c>/<c>_selectedCustomerName</c>)،
    /// فيصلح لأي شكل عرض — قائمة منسدلة أو حقل قراءة + زر اختيار.
    /// </summary>
    /// <param name="customerId">معرّف العميل المختار (0/سالب = بلا عميل).</param>
    /// <param name="customerName">اسم العميل المختار — يُستخدم لاستبعاد «عميل نقدي».</param>
    public static bool HasRealCustomer(int customerId, string? customerName)
        => customerId > 0 && !IsCashCustomerName(customerName);

    /// <summary>
    /// يفتح <see cref="frmCustomerSelection"/> في وضع «اختيار عميل للبيع الآجل أو المختلط»
    /// (مع استبعاد العميل النقدي) ويُعيد العميل المختار، أو <c>null</c> عند الإلغاء أو الخطأ.
    /// </summary>
    public static CustomerDto? PickCustomerForDeferredSale(IServiceProvider serviceProvider, IWin32Window owner)
    {
        try
        {
            using var form = serviceProvider.GetRequiredService<frmCustomerSelection>();
            form.ConfigureForDeferredSale();

            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة من الخدمة.
            CustomerDto? picked = null;
            form.DataBack += (_, customer) => picked = customer;

            return form.ShowDialog(owner) == DialogResult.OK ? picked : null;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء فتح منتقي العميل للبيع الآجل");
            return null;
        }
    }
}
