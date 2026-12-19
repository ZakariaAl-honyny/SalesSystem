using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// مستوى واحد في سلّم التفكيك الهرمي: معامل التحويل واسم الوحدة كما يقرأه المستخدم.
/// </summary>
/// <param name="Factor">عدد الوحدات الأساسية في هذه الوحدة (<c>Factor &gt; 0</c> فقط يدخل السلّم).</param>
/// <param name="Name">اسم الوحدة المعروض (قد يكون فارغاً فيُعرض الرقم وحده).</param>
public readonly record struct QuantityBreakdownLevel(decimal Factor, string Name);

/// <summary>
/// البيت الواحد لعرض الكمية بالتفكيك الهرمي بباقي القسمة (<c>BR-200</c>…<c>BR-204</c> ·
/// <c>RULE-N169</c>/<c>RULE-N171</c>/<c>RULE-N172</c>): «2 كرتون و 1 باكت و 1 حبة» بدل «2.291 كرتون».
/// <para>
/// القواعد المطبَّقة حرفياً: الوحدات تُرتَّب من أكبر <c>Factor</c> إلى أصغره (<c>BR-200</c>) ·
/// <c>Factor &lt;= 0</c> يُستبعد فلا قسمة على صفر (<c>BR-202</c>) · كل مستوى = <c>⌊المتبقي ÷ Factor⌋</c>
/// والباقي يُكمل السلّم · المستويات الصفرية تُحذف ويُفصل بـ« و » بلا «و» قبل الأول (<c>BR-201</c>) ·
/// الرصيد <c>0</c> يُعرض <c>0</c> + اسم الوحدة الأساسية · المستوى الأخير وحده يقبل كسوراً
/// (<c>2 كرتون و 1.5 كيلو</c>) لأن وحدات الوزن/الطول تُقاس بها.
/// </para>
/// <para>
/// <b>لا</b> ألوان ولا واجهة ولا رسائل ولا وصول لخدمات: هذا الـHelper يُعيد نصاً فقط، والقراءة
/// من <c>WarehouseStocks.Quantity</c> مسؤولية الشاشة المستهلكة (لا حساب من حركات المخزون).
/// </para>
/// <para>
/// أي شاشة تحتاج تنسيقاً مختلفاً <b>توسّع هذا الـHelper</b> ولا تنسخ الخوارزمية داخل <c>frm*.cs</c>
/// (<c>BR-204</c>) — والتنسيق الرقمي كله من <see cref="clsFormat"/> الحيّ (منازل الكميات/الأعداد ·
/// فاصل الكسر · الأرقام العربية) فلا تُكتب صيغة رقمية هنا.
/// </para>
/// </summary>
public static class QuantityBreakdownHelper
{
    /// <summary>فاصل الأجزاء — «و» محاطة بمسافتين، ولا تسبق الجزء الأول (<c>BR-201</c>).</summary>
    private const string PartSeparator = " و ";

    /// <summary>
    /// نص الكمية المتاحة من وحدات الصنف نفسها — الواجهة التي تستهلكها الشاشات التي تملك
    /// <c>IReadOnlyList&lt;ProductUnitDto&gt;</c> (منتقي الأصناف · شاشات الجرد · التقارير).
    /// </summary>
    /// <param name="units">وحدات الصنف كما وردت من <c>GetProductUnitsAsync</c> (قد تكون <c>null</c>).</param>
    /// <param name="baseQuantity">الرصيد بالوحدة الأساسية — يُقرأ من <c>WarehouseStocks.Quantity</c> فقط.</param>
    /// <remarks>
    /// الوحدة الأساسية تُستخرج من القائمة نفسها (<c>IsBaseUnit</c> أو <c>Factor == 1</c>) كي يُعرض
    /// «0 حبة» لا «0»؛ وإن لم تُعرَّف وحدة أساسية يبقى الاسم فارغاً بلا اختراع اسم.
    /// </remarks>
    public static string Describe(IEnumerable<ProductUnitDto>? units, decimal baseQuantity)
    {
        if (units is null)
            return Describe(baseQuantity, null, null);

        var list = units as IList<ProductUnitDto> ?? units.ToList();

        var baseUnit = list.FirstOrDefault(u => u.IsBaseUnit)
                       ?? list.FirstOrDefault(u => u.ConversionFactor == 1m);

        var levels = list
            .Where(u => u.ConversionFactor > 0m)                                    // BR-202
            .Select(u => new QuantityBreakdownLevel(u.ConversionFactor, UnitDisplayName(u)));

        return Describe(baseQuantity, baseUnit?.UnitName, levels);
    }

    /// <summary>
    /// المتن الأساسي بلا ارتباط بـDTO — يستهلكه أي مصدر كميات آخر (سطور مخزون · تقرير) بالسلّم نفسه.
    /// </summary>
    /// <param name="baseQuantity">الكمية بالوحدة الأساسية.</param>
    /// <param name="baseUnitName">اسم الوحدة الأساسية عند غياب سلّم صالح (يُعرض مع الكمية الخام).</param>
    /// <param name="levels">مستويات السلّم بأي ترتيب — تُرتَّب هنا تنازلياً بـ<see cref="QuantityBreakdownLevel.Factor"/>.</param>
    public static string Describe(decimal baseQuantity, string? baseUnitName, IEnumerable<QuantityBreakdownLevel>? levels)
    {
        try
        {
            return _Describe(baseQuantity, baseUnitName, levels);
        }
        catch (Exception)
        {
            // عقد هذا الـHelper: لا يرمي أبداً — أي شذوذ بيانات يعود رقماً خاماً بدل إسقاط الشاشة.
            return _WithUnitName(clsFormat.Quantity(baseQuantity), baseUnitName);
        }
    }

    /// <summary>
    /// اسم الوحدة المعروض: الاسم المسجَّل، وإلا «وحدة &lt;المعرّف&gt;» بدل فراغ في منتصف النص.
    /// </summary>
    /// <param name="unit">وحدة الصنف كما وردت من العقد.</param>
    /// <remarks>
    /// تُستهلك في شبكة الوحدات وفي رسالة التحقّق معاً فلا يُكرَّر نص البديل في الشاشات (<c>RULE-N169</c>).
    /// </remarks>
    public static string UnitDisplayName(ProductUnitDto unit)
        => string.IsNullOrWhiteSpace(unit.UnitName) ? $"وحدة {unit.UnitId}" : unit.UnitName.Trim();

    // ── المتن ──────────────────────────────────────────────────────────────

    private static string _Describe(decimal baseQuantity, string? baseUnitName, IEnumerable<QuantityBreakdownLevel>? levels)
    {
        string baseName = (baseUnitName ?? string.Empty).Trim();

        // BR-201 — الرصيد صفر (أو سالب نظرياً) يُعرض «0» + اسم الوحدة الأساسية، لا نصاً فارغاً.
        if (baseQuantity <= 0m)
            return _WithUnitName("0", baseName);

        var ordered = levels is null
            ? new List<QuantityBreakdownLevel>()
            : levels.Where(l => l.Factor > 0m)                                          // BR-202
                    .OrderByDescending(l => l.Factor)                                   // BR-200
                    .ToList();

        // BR-202 — لا وحدات معرَّفة: الرصيد الخام + اسم الوحدة الأساسية.
        if (ordered.Count == 0)
            return _WithUnitName(clsFormat.Quantity(baseQuantity), baseName);

        var parts = new List<string>(ordered.Count);
        decimal remaining = baseQuantity;

        for (int index = 0; index < ordered.Count; index++)
        {
            var level = ordered[index];
            string unitName = _LevelName(level, baseName);
            bool isLastLevel = index == ordered.Count - 1;

            // BR-201 — المستوى الأخير وحده يقبل كسوراً (وحدات الوزن/الطول).
            if (isLastLevel)
            {
                string lastText = _FormatLastLevel(remaining);
                if (lastText.Length > 0)
                    parts.Add(_WithUnitName(lastText, unitName));

                break;
            }

            decimal count = Math.Floor(remaining / level.Factor);                       // BR-200 — بلا تقريب
            if (count <= 0m) continue;                                                  // BR-201 — المستوى الصفري يُحذف

            parts.Add(_WithUnitName(clsFormat.Number(count), unitName));
            remaining -= count * level.Factor;                                          // الباقي يكمل السلّم
        }

        if (parts.Count == 0)
            return _WithUnitName(clsFormat.Quantity(baseQuantity), baseName);

        return string.Join(PartSeparator, parts);
    }

    /// <summary>المستوى الأخير: كسر مسموح، وأصفار الكسر الزائدة تُحذف («1» لا «1.000» · «1.5» لا «1.500»).</summary>
    private static string _FormatLastLevel(decimal remaining)
    {
        if (remaining <= 0m) return string.Empty;

        string text = _TrimTrailingFractionZeros(clsFormat.Quantity(remaining));

        // قيمة أصغر من منازل الكميات الحيّة تُنسَّق «0» — لا تُعرض كمية صفرية.
        return _IsZeroText(text) ? string.Empty : text;
    }

    private static string _LevelName(QuantityBreakdownLevel level, string baseName)
    {
        if (!string.IsNullOrWhiteSpace(level.Name))
            return level.Name.Trim();

        // مستوى بلا اسم: يُستعار اسم الوحدة الأساسية للوحدة الأساسية وحدها (Factor == 1).
        return level.Factor == 1m ? baseName : string.Empty;
    }

    /// <summary>يحذف أصفار الكسر الأخيرة بعد فاصل الكسر الحيّ، ثم الفاصل نفسه إن خلا الكسر.</summary>
    /// <remarks>
    /// فاصل الكسر يُقرأ من إعدادات التنسيق الحيّة (<see cref="clsFormat.DecimalSeparator"/>) لأن
    /// الأرقام العربية تحوّل الأرقام لا الفاصل — فلا تُفترض «.» ولا «,» ولا يُلمس رقم صحيح بلا كسر.
    /// </remarks>
    private static string _TrimTrailingFractionZeros(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        string separator = clsFormat.Get(clsFormat.DecimalSeparator);
        if (separator != ",") separator = ".";

        int separatorIndex = text.LastIndexOf(separator, StringComparison.Ordinal);
        if (separatorIndex < 0 || separatorIndex == text.Length - 1) return text;

        int end = text.Length;
        while (end > separatorIndex + 1 && _IsZeroChar(text[end - 1]))
            end--;

        return end == separatorIndex + 1 ? text[..separatorIndex] : text[..end];
    }

    private static string _WithUnitName(string value, string? unitName)
    {
        string name = (unitName ?? string.Empty).Trim();

        if (value.Length == 0) return name;
        return name.Length == 0 ? value : $"{value} {name}";
    }

    private static bool _IsZeroChar(char c) => c == '0' || c == '\u0660';

    private static bool _IsZeroText(string text)
    {
        if (text.Length == 0) return true;

        foreach (char c in text)
        {
            if (!_IsZeroChar(c)) return false;
        }

        return true;
    }
}
