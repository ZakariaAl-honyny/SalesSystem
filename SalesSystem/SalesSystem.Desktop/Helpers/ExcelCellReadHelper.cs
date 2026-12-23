using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقراءة خلايا Excel في شاشات الاستيراد (<c>RULE-N169</c>…<c>RULE-N172</c>):
/// نص مقتطع · قيمة عشرية بلا صفر صامت · تاريخ بصيغ معتمدة · رقم صحيح موجب · نعم/لا · صف فارغ ·
/// تطبيع قيمة خلية للمقارنة مع صف المثال.
/// <para>
/// لا ألوان ولا <c>clsFormat</c> ولا رسالة تخص شاشة بعينها: كل رسالة تُبنى من
/// <c>columnLabel</c> الذي يمرّره المستدعي، وحكم الصف ورفضه يبقى في الشاشة.
/// </para>
/// </summary>
public static class ExcelCellReadHelper
{
    /// <summary>أنماط النص الرقمي المقبولة: إشارة وفاصلة عشرية ومسافات طرفية فقط — بلا فواصل آلاف نصية.</summary>
    public const NumberStyles PlainDecimalStyles =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    /// <summary>نص الخلية مقتطعاً — الخلية الغائبة أو الفارغة تُعيد نصاً فارغاً.</summary>
    public static string ReadText(IXLCell? cell)
        => cell is null || cell.IsEmpty() ? string.Empty : cell.GetString().Trim();

    /// <summary>
    /// يقرأ قيمة عشرية: الخلية الفارغة ⇒ <c>null</c> (تتحول إلى 0 أو null حسب العمود)،
    /// والخلايا الرقمية عبر <c>TryGetValue&lt;decimal&gt;</c>، والنص الرقمي الواضح فقط (نقطة عشرية بلا فواصل آلاف)،
    /// والنص غير الرقمي أو الملتبس ⇒ خطأ صف «قيمة غير رقمية» ولا يتحول صامتاً إلى صفر.
    /// </summary>
    public static decimal? ReadDecimal(IXLCell? cell, string columnLabel, List<string> errors)
    {
        if (cell is null || cell.IsEmpty()) return null;

        if (cell.TryGetValue<decimal>(out decimal parsed)) return parsed;

        string raw = cell.GetString().Trim();
        if (raw.Length == 0) return null;

        if (decimal.TryParse(raw, PlainDecimalStyles, CultureInfo.InvariantCulture, out parsed))
            return parsed;

        // الثقافة الحالية تُستعمل فقط إن كانت فاصلة الكسر لديها هي نفسها النقطة (فلا يُفسَّر «1,5» صامتاً كـ15).
        if (string.Equals(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator,
                CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator, StringComparison.Ordinal)
            && decimal.TryParse(raw, PlainDecimalStyles, CultureInfo.CurrentCulture, out parsed))
            return parsed;

        errors.Add($"قيمة غير رقمية في عمود «{columnLabel}»");
        return null;
    }

    /// <summary>
    /// يقرأ تاريخاً من خلية: خلية تاريخ حقيقية، أو نص بصيغ معتمدة (<c>dd/MM/yyyy</c> · <c>yyyy-MM-dd</c> · <c>dd-MM-yyyy</c> …).
    /// <paramref name="invalidFormat"/> = <c>true</c> عند وجود نص غير قابل للقراءة (فرق عن الخلية الفارغة).
    /// </summary>
    public static DateTime? ReadDate(IXLCell? cell, out bool invalidFormat)
    {
        invalidFormat = false;
        if (cell is null || cell.IsEmpty()) return null;

        if (cell.DataType == XLDataType.DateTime)
            return cell.GetDateTime().Date;

        string raw = cell.GetString().Trim();
        if (raw.Length == 0) return null;

        string[] formats =
        {
            "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd",
            "dd/MM/yyyy HH:mm", "yyyy-MM-dd HH:mm:ss"
        };

        if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            return parsed.Date;

        if (DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed))
            return parsed.Date;

        invalidFormat = true;
        return null;
    }

    /// <summary>يقرأ رقماً صحيحاً موجباً (خلايا رقمية أو نص صحيح) — <c>false</c> لغير ذلك.</summary>
    public static bool TryReadPositiveInt(IXLCell? cell, out int value)
    {
        value = 0;
        if (cell is null || cell.IsEmpty()) return false;

        if (cell.TryGetValue<decimal>(out decimal number))
        {
            if (number <= 0m || number != decimal.Truncate(number) || number > int.MaxValue) return false;
            value = (int)number;
            return true;
        }

        string raw = cell.GetString().Trim();
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value > 0;
    }

    /// <summary>
    /// يقرأ «نعم/لا»: خلية منطقية · رقم 1/0 · أو نص <c>نعم/لا/yes/no/true/false/1/0</c>.
    /// الخلية الفارغة ⇒ <c>true</c> بقيمة <c>false</c>، وأي نص آخر ⇒ <c>false</c> (قيمة غير صالحة).
    /// </summary>
    public static bool TryReadTrackExpiry(IXLCell? cell, out bool value)
    {
        value = false;
        if (cell is null || cell.IsEmpty()) return true;

        if (cell.DataType == XLDataType.Boolean)
        {
            value = cell.GetBoolean();
            return true;
        }

        if (cell.DataType == XLDataType.Number)
        {
            double number = cell.GetDouble();
            if (number == 1d) { value = true; return true; }
            if (number == 0d) { value = false; return true; }
            return false;
        }

        string text = cell.GetString().Trim();
        if (text.Length == 0) return true;

        if (text.SameText("نعم") || text.SameText("yes") || text.SameText("true") || text == "1")
        {
            value = true;
            return true;
        }

        if (text.SameText("لا") || text.SameText("no") || text.SameText("false") || text == "0")
        {
            value = false;
            return true;
        }

        return false;
    }

    /// <summary>هل الصف فارغ تماماً عبر الأعمدة من 1 إلى <paramref name="lastCol"/>؟</summary>
    public static bool IsRowEmpty(IXLWorksheet ws, int rowNo, int lastCol)
    {
        for (int col = 1; col <= lastCol; col++)
        {
            if (!ws.Cell(rowNo, col).IsEmpty()) return false;
        }

        return true;
    }

    /// <summary>تطبيع قيمة خلية للمقارنة: نص مقتطع، رقم بصيغة ثقافية ثابتة، تاريخ بصيغة موحّدة، وفراغ ⇒ فارغ.</summary>
    public static string NormalizeForCompare(IXLCell cell)
    {
        if (cell is null || cell.IsEmpty()) return string.Empty;

        if (cell.DataType == XLDataType.Number)
            return cell.GetDouble().ToString("0.############", CultureInfo.InvariantCulture);

        if (cell.DataType == XLDataType.DateTime)
            return cell.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (cell.DataType == XLDataType.Boolean)
            return cell.GetBoolean() ? "true" : "false";

        return cell.GetString().Trim();
    }

    /// <summary>
    /// يبني خريطة «مفتاح الحقل ← رقم عمود الرأس» بالاسم لا بالترتيب من خريطة الأسماء البديلة للشاشة،
    /// ويجمع الرؤوس الإلزامية الناقصة بتسمياتها العربية (<c>RULE-N171</c>: منطق واحد للشاشتين).
    /// </summary>
    /// <param name="ws">الورقة.</param>
    /// <param name="headerRowNo">رقم صف الرؤوس (1-based).</param>
    /// <param name="lastCol">آخر عمود مستخدم.</param>
    /// <param name="aliases">خريطة الشاشة: اسم الرأس ← مفتاح الحقل.</param>
    /// <param name="required">الرؤوس الإلزامية: (مفتاح الحقل ← التسمية العربية).</param>
    /// <param name="missingHeaders">تسميات الرؤوس الإلزامية الغائبة.</param>
    public static Dictionary<string, int> ReadHeaderMap(
        IXLWorksheet ws,
        int headerRowNo,
        int lastCol,
        IReadOnlyDictionary<string, string> aliases,
        IReadOnlyList<(string Field, string Label)> required,
        out List<string> missingHeaders)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int col = 1; col <= lastCol; col++)
        {
            string header = ws.Cell(headerRowNo, col).GetString().Trim();
            if (header.Length == 0) continue;
            if (!aliases.TryGetValue(header, out string? field)) continue;
            if (!map.ContainsKey(field)) map[field] = col;
        }

        missingHeaders = new List<string>();
        foreach (var (field, label) in required)
        {
            if (!map.ContainsKey(field)) missingHeaders.Add(label);
        }

        return map;
    }

    // ── أدوات صف المعاينة (DataTable) — البيت الواحد للشاشتين ────────────────

    /// <summary>نص قيمة عمود في صف معاينة مقتطعاً — الخلية الفارغة/DBNull ⇒ نص فارغ.</summary>
    public static string TextOf(DataRow row, string column)
        => (row[column]?.ToString() ?? string.Empty).Trim();

    /// <summary>قيمة عشرية من عمود صف معاينة — أي خلية غير عشرية (فارغة أو نص) تُقرأ صفراً بلا رمي.</summary>
    public static decimal DecimalOf(DataRow row, string column)
        => row[column] is decimal value ? value : 0m;

    /// <summary>يوسم صف المعاينة برفض قاطع («خطأ» + السبب + <c>IsValid = false</c>).</summary>
    public static void RejectPreviewRow(DataRow row, string reason)
    {
        row["Status"] = "خطأ";
        row["Message"] = reason;
        row["IsValid"] = false;
    }
}
