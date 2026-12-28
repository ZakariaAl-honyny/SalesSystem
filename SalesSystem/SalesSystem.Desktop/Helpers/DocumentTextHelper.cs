namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد للنصوص الثابتة المشتركة بين شاشات قوائم المستندات
/// (<c>RULE-N169</c>…<c>RULE-N172</c>): اسم العميل النقدي الافتراضي ونص حالة المستند.
/// <para>
/// كانت هذه النصوص مكرّرة حرفياً في شاشات القوائم — نسختان لاسم العميل النقدي ونسختان لنص
/// الحالة — فكان تصحيح نص عربي واحد يتطلّب لمس أكثر من ملف شاشة، وهو ما ينفيه معيار التعديل
/// الواحد (<c>RULE-N171</c>) وسقف التكرار (<c>RULE-N172</c>).
/// </para>
/// <para>
/// النصوص هنا منقولة **حرفياً** من الشاشات القائمة (لا ترجمة ولا إعادة صياغة) كي يبقى ما يراه
/// المستخدم في الشبكة والتصفية والتصدير كما هو بالضبط بعد توحيد المصدر. والحالات تطابق
/// <c>InvoiceStatus</c> (<c>Draft = 1</c> · <c>Posted = 2</c> · <c>Cancelled = 3</c> — <c>RULE-019</c>).
/// </para>
/// <para>
/// يضمّ أيضاً ربط وقراءة قوائم طرق الدفع (<c>BindPaymentMethods</c> · <c>SelectPaymentMethod</c> ·
/// <c>GetSelectedPaymentMethod</c>): نصوص عربية + ربط قوائم طرق الدفع — بلا رسائل ولا ألوان ولا وصول لخدمات.
/// </para>
/// </remarks>
public static class DocumentTextHelper
{
    /// <summary>
    /// اسم العميل النقدي الافتراضي للفاتورة بلا عميل مسجَّل — يُستهلك في
    /// <c>frmListSales</c> و<c>frmListReturns</c> (الشاشتان كانتا تعلنانه ثابتاً محلّياً — <c>RULE-N172</c>).
    /// </summary>
    /// <remarks>النص منقول حرفياً من <c>frmListSales.cs:15</c> و<c>frmListReturns.cs:13</c>.</remarks>
    public const string CashCustomerName = "عميل نقدي";

    /// <summary>
    /// اسم العميل المعروض: اسم العميل إن وُجد، وإلا <see cref="CashCustomerName"/>
    /// (<c>RULE-N169</c> — بيت واحد بدل تكرار الشرط في كل شاشة قوائم).
    /// </summary>
    /// <param name="name">اسم العميل كما جاء من عقد البيانات (قد يكون فارغاً).</param>
    public static string CashCustomerNameOr(string? name)
        => string.IsNullOrWhiteSpace(name) ? CashCustomerName : name;

    /// <summary>
    /// نص حالة المستند بالعربية لحالة <c>InvoiceStatus</c>: مسودة · مرحل · ملغي · غير معروف
    /// — يُستهلك في <c>frmListSales</c> و<c>frmListPurchases</c> (كانتا تكرّران نفس الدالة المحلّية — <c>RULE-N172</c>).
    /// </summary>
    /// <param name="status">حالة المستند (<c>Draft = 1</c> · <c>Posted = 2</c> · <c>Cancelled = 3</c>).</param>
    public static string StatusText(byte status) => status switch
    {
        1 => "مسودة",
        2 => "مرحل",
        3 => "ملغي",
        _ => "غير معروف"
    };

    /// <summary>
    /// أزواج (قيمة الحالة ↔ نصها) لقوائم التصفية — المصدر الوحيد، فلا تُكتب الأزواج في شاشة (<c>RULE-N169</c>).
    /// </summary>
    /// <remarks>
    /// النصوص تُقرأ من <see cref="StatusText(byte)"/> نفسها ولا تُكرَّر هنا (<c>RULE-N171</c>).
    /// العنصر المحايد «الكل» (القيمة <c>0</c>) ليس نص حالة، فيبقى محلّياً في كل شاشة.
    /// </remarks>
    public static IReadOnlyList<(byte Value, string Text)> StatusOptions { get; } =
        new (byte Value, string Text)[]
        {
            (1, StatusText(1)),
            (2, StatusText(2)),
            (3, StatusText(3))
        };

    /// <summary>
    /// نص طريقة الدفع بالعربية لقيمة <see cref="SalesSystem.DTO.Enums.PaymentMethod"/>:
    /// نقدي · شيك · تحويل بنكي · بطاقة ائتمان — البيت الواحد لطريقة الدفع (<c>RULE-N169</c>…<c>RULE-N172</c>).
    /// </summary>
    /// <param name="paymentMethod">قيمة طريقة الدفع (<c>1</c> نقدي · <c>2</c> شيك · <c>3</c> تحويل بنكي · <c>4</c> بطاقة ائتمان).</param>
    public static string PaymentMethodText(byte paymentMethod) => paymentMethod switch
    {
        1 => "نقدي",
        2 => "شيك",
        3 => "تحويل بنكي",
        4 => "بطاقة ائتمان",
        _ => "غير معروف"
    };

    /// <summary>
    /// أزواج (قيمة طريقة الدفع ↔ نصها) لقوائم الاختيار والتصفية — المصدر الوحيد،
    /// والنصوص تُقرأ من <see cref="PaymentMethodText(byte)"/> نفسها ولا تُكرَّر هنا (<c>RULE-N171</c>).
    /// </summary>
    public static IReadOnlyList<(byte Value, string Text)> PaymentMethodOptions { get; } =
        new (byte Value, string Text)[]
        {
            (1, PaymentMethodText(1)),
            (2, PaymentMethodText(2)),
            (3, PaymentMethodText(3)),
            (4, PaymentMethodText(4))
        };

    /// <summary>
    /// تعبئة قائمة طرق الدفع من <see cref="PaymentMethodOptions"/> — البيت الواحد لربط طرق الدفع
    /// (<c>RULE-N169</c>…<c>RULE-N172</c>): كانت <c>BindPaymentMethods</c> مكرّرة حرفياً في ثلاثة
    /// محرّرات بمجلد <c>Screens/CashDocuments/Controls</c>.
    /// </summary>
    /// <param name="combo">قائمة طرق الدفع (<c>cmbPaymentMethod</c>).</param>
    public static void BindPaymentMethods(ComboBox combo)
    {
        combo.DisplayMember = "Text";
        combo.ValueMember = "Value";
        combo.DataSource = PaymentMethodOptions
            .Select(o => new { o.Value, o.Text })
            .ToList();
        combo.SelectedIndex = 0;
    }

    /// <summary>
    /// اختيار طريقة الدفع بالقيمة مع تجاهل الاختيار المكرّر والقيمة الافتراضية (<c>0</c> ⇒ نقدي)
    /// — منقول حرفياً من النسخ المحلّية الثلاث (متطابقة).
    /// </summary>
    /// <param name="combo">قائمة طرق الدفع (<c>cmbPaymentMethod</c>).</param>
    /// <param name="value">قيمة طريقة الدفع المطلوبة (<c>0</c> تُعامَل كـ<c>1</c>).</param>
    public static void SelectPaymentMethod(ComboBox combo, byte value)
    {
        byte target = value == 0 ? (byte)1 : value;

        combo.SelectedValue = target;
        if (ComboBoxSelectionHelper.TryGetSelectedId(combo) == target) return;

        for (int i = 0; i < PaymentMethodOptions.Count; i++)
        {
            if (PaymentMethodOptions[i].Value != target) continue;
            if (i < combo.Items.Count) combo.SelectedIndex = i;
            return;
        }

        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    /// <summary>
    /// طريقة الدفع المختارة حاليّاً — والقيمة الافتراضية <c>1</c> (نقدي) عند غياب اختيار صالح
    /// — منقول حرفياً من النسخ المحلّية الثلاث (متطابقة).
    /// </summary>
    /// <param name="combo">قائمة طرق الدفع (<c>cmbPaymentMethod</c>).</param>
    public static byte GetSelectedPaymentMethod(ComboBox combo)
    {
        switch (combo.SelectedValue)
        {
            case byte b when b > 0:
                return b;
            case short s when s > 0 && s <= byte.MaxValue:
                return (byte)s;
            case int i when i > 0 && i <= byte.MaxValue:
                return (byte)i;
            case long l when l > 0 && l <= byte.MaxValue:
                return (byte)l;
            default:
                return (byte)1;
        }
    }
}
