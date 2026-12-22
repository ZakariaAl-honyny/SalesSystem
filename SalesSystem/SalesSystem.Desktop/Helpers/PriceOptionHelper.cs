using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// خيار واحد في قائمة «نوع السعر» (تجزئة / جملة): النص المعروض + السعر المرتبط به + هل هو سعر الجملة.
/// </summary>
public sealed record PriceOption(string Label, decimal Price, bool IsWholesale)
{
    public override string ToString() => Label;
}

/// <summary>
/// البيت الواحد لقواعد «نوع السعر: تجزئة / جملة» (RULE-N169 · RULE-N172):
/// بناء الخيارات من وحدة الصنف · مطابقة النوع لسعر محفوظ · فحص صلاحية سعر الجملة.
/// <para>
/// لا تُكرَّر هذه الشروط في أي شاشة: الشاشة تستهلك <see cref="BuildOptions"/> و<see cref="BuildPriceValues"/>
/// و<see cref="FindOptionForPrice"/> و<see cref="FormatPrice"/> و<see cref="ValidateWholesale"/> فقط — وممنوع نسخ صيغة الشرط أو تنسيق السعر خارج هذا الملف.
/// </para>
/// </summary>
public static class PriceOptionHelper
{
    public const string RetailPrefix = "تجزئة";
    public const string WholesalePrefix = "جملة";

    /// <summary>
    /// خيارات «نوع السعر» لوحدة الصنف المختارة.
    /// التجزئة أولاً دائماً بسعر <see cref="ProductUnitDto.SalePrice"/>، والجملة ثانياً فقط إذا كان
    /// <see cref="ProductUnitDto.WholesalePrice"/> صالحاً (<c>&gt; 0</c> و<c>&lt; SalePrice</c> تماماً).
    /// وحدة <c>null</c> ⇒ قائمة فارغة.
    /// </summary>
    public static IReadOnlyList<PriceOption> BuildOptions(ProductUnitDto? unit)
    {
        if (unit is null) return Array.Empty<PriceOption>();

        var options = new List<PriceOption>
        {
            new($"{RetailPrefix} — {clsFormat.Money(unit.SalePrice)}", unit.SalePrice, IsWholesale: false)
        };

        if (ValidWholesale(unit) is decimal wholesale)
            options.Add(new PriceOption($"{WholesalePrefix} — {clsFormat.Money(wholesale)}", wholesale, IsWholesale: true));

        return options;
    }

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
    /// يستهلكه <see cref="BuildOptions"/> و<see cref="BuildPriceValues"/> معاً — ممنوع تكراره في أي شاشة.
    /// </summary>
    private static decimal? ValidWholesale(ProductUnitDto? unit)
    {
        if (unit is null) return null;

        return unit.WholesalePrice is decimal wholesale && wholesale > 0m && wholesale < unit.SalePrice
            ? wholesale
            : null;
    }

    /// <summary>
    /// إعادة اختيار «نوع السعر» عند تحميل سطر محفوظ أو تعديل السعر (لا يُغيِّر السعر):
    /// خيار الجملة إن وُجد سعره يساوي <paramref name="price"/> بالضبط، وإلا أول خيار (التجزئة) إن وُجدت خيارات، وإلا <c>null</c>.
    /// </summary>
    public static PriceOption? FindOptionForPrice(IReadOnlyList<PriceOption> options, decimal price)
    {
        if (options is null || options.Count == 0) return null;

        return options.FirstOrDefault(o => o.IsWholesale && o.Price == price) ?? options[0];
    }

    /// <summary>
    /// فحص صلاحية سعر الجملة قبل الحفظ (لشاشة الصنف): سعر الجملة اختياري
    /// (<c>null</c>/<c>0</c> ⇒ لا خطأ)، وسعر التجزئة لا يكون سالباً، وسعر الجملة لا يتجاوز سعر التجزئة.
    /// يُرجع رسالة عربية عند المخالفة أو <c>null</c> عند الصحة.
    /// </summary>
    public static string? ValidateWholesale(decimal salePrice, decimal? wholesalePrice)
    {
        if (wholesalePrice is null or 0m) return null;

        if (salePrice < 0m)
            return "سعر التجزئة لا يمكن أن يكون سالباً.";

        if (wholesalePrice > salePrice)
            return "سعر الجملة يجب أن يكون أقل من أو يساوي سعر التجزئة.";

        return null;
    }
}
