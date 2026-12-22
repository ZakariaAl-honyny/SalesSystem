using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقواعد «نوع السعر: تجزئة / جملة» (RULE-N169 · RULE-N172):
/// بناء قيم الأسعار من وحدة الصنف · تنسيق السعر · فحص صلاحية سعر الجملة.
/// <para>
/// لا تُكرَّر هذه الشروط في أي شاشة: الشاشة تستهلك <see cref="BuildPriceValues"/>
/// و<see cref="FormatPrice"/> و<see cref="ValidateWholesale"/> فقط — وممنوع نسخ صيغة الشرط أو تنسيق السعر خارج هذا الملف.
/// </para>
/// </summary>
public static class PriceOptionHelper
{
    /// <summary>
    /// قيم الأسعار المعروضة في كومبو السعر (شاشة المبيعات): التجزئة أولاً دائماً، ثم الجملة فقط إذا كانت
    /// صالحة (<c>&gt; 0</c> و<c>&lt; SalePrice</c> تماماً) — وحدة <c>null</c> ⇒ قائمة فارغة.
    /// </summary>
    public static IReadOnlyList<decimal> BuildPriceValues(ProductUnitDto? unit)
    {
        if (unit is null) return Array.Empty<decimal>();

        var values = new List<decimal> { unit.SalePrice };
        if (ValidWholesale(unit) is decimal wholesale)
            values.Add(wholesale);

        return values;
    }

    /// <summary>تنسيق سعر للعرض/الكتابة في الحقل (بلا أصفار ذيلية زائدة).</summary>
    public static string FormatPrice(decimal price) => price.ToString("0.###");

    /// <summary>
    /// الشرط الواحد لصلاحية سعر الجملة: أكبر من صفر وأصغر تماماً من سعر التجزئة (الأصغر هو الجملة).
    /// يستهلكه <see cref="BuildPriceValues"/> وحده — ممنوع تكراره في أي شاشة.
    /// </summary>
    private static decimal? ValidWholesale(ProductUnitDto? unit)
    {
        if (unit is null) return null;

        return unit.WholesalePrice is decimal wholesale && wholesale > 0m && wholesale < unit.SalePrice
            ? wholesale
            : null;
    }

    /// <summary>
    /// فحص صلاحية سعر الجملة قبل الحفظ (لشاشة الصنف): سعر التجزئة لا يكون سالباً، وسعر الجملة اختياري
    /// (<c>null</c>/<c>0</c> ⇒ لا خطأ)، وإن وُجد فيجب أن يكون <b>أصغر تماماً</b> من سعر التجزئة
    /// (نفس شرط <see cref="ValidWholesale"/>).
    /// يُرجع رسالة عربية عند المخالفة أو <c>null</c> عند الصحة.
    /// </summary>
    public static string? ValidateWholesale(decimal salePrice, decimal? wholesalePrice)
    {
        if (salePrice < 0m)
            return "سعر التجزئة لا يمكن أن يكون سالباً.";

        if (wholesalePrice is not decimal wholesale || wholesale <= 0m) return null;

        if (wholesale >= salePrice)
            return "سعر الجملة يجب أن يكون أقل من سعر التجزئة.";

        return null;
    }
}
