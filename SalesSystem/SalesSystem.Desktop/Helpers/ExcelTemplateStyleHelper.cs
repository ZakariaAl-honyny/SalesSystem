using ClosedXML.Excel;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لتنسيق قوالب Excel الخضراء المشتركة بين شاشات الاستيراد/التنزيل
/// (<c>RULE-N169</c>…<c>RULE-N172</c>): اتجاه RTL وخط Tahoma على الورقة · صف عنوان/شرح مدموج ·
/// صف رأس أعمدة أخضر مُجمَّد · صف مثال مميّز · منطقة بيانات بحدود وتلوين متبادل خفيف وتنسيقات
/// أرقام/تاريخ حسب الأعمدة · ورقة «تعليمات» بعنوان وسطور.
/// <para>
/// كل الألوان تُقرأ من ثيم النظام (<see cref="GreenThemeHelper"/> و<see cref="ThemePalette"/>)
/// وتُحوَّل إلى <see cref="XLColor"/> — لا قيمة لون حرفية في هذا الملف (<c>RULE-N112</c>/<c>RULE-N54</c>).
/// الشاشات تستهلك هذه الدوال ولا تكرّر التنسيق.
/// </para>
/// </summary>
public static class ExcelTemplateStyleHelper
{
    /// <summary>خط الورقة الموحّد (RULE-N21).</summary>
    public const string FontName = "Tahoma";

    // ── صيغ تنسيق أرقام/تاريخ Excel (Minor #6 · N2 · RULE-N169/N171) ───────────
    // لا نص صيغة حرفي في أي شاشة، ولا نسخة ثانية من بناء الصيغ هنا: البيت الواحد للبناء
    // هو ExportHelper (BuildNumberFormat/LiveDecimals/ResolveDateNumberFormat/MapExcelDatePattern).
    // الخصائص معبَّرة (تُقرأ عند كل استخدام) فتتبع أي تغيير في إعدادات التنسيق بلا مسّ شاشة.

    private const string DefaultExcelDateFormat = "dd/mm/yyyy";

    /// <summary>صيغة العدد الصحيح (أكواد/معرّفات/أعداد بلا كسور) — من ثابت البيت الواحد.</summary>
    public static string IntegerFormat => ExportHelper.IntegerNumberFormat;

    /// <summary>صيغة المبالغ المالية بمنازل المبالغ الحيّة (<c>clsFormat.MoneyDecimals</c>).</summary>
    public static string MoneyFormat
        => ExportHelper.BuildNumberFormat(ExportHelper.LiveDecimals(clsFormat.MoneyDecimals));

    /// <summary>صيغة الكميات بمنازل الكميات الحيّة (<c>clsFormat.QuantityDecimals</c> — 3 افتراضاً).</summary>
    public static string QuantityFormat
        => ExportHelper.BuildNumberFormat(ExportHelper.LiveDecimals(clsFormat.QuantityDecimals));

    /// <summary>صيغة معامل التحويل: منازل عشرية اختيارية (<c>#</c>) فلا تظهر أصفار زائدة.</summary>
    public static string FactorFormat
        => ExportHelper.BuildNumberFormat(ExportHelper.LiveDecimals(clsFormat.QuantityDecimals), optionalDecimals: true);

    /// <summary>
    /// صيغة تاريخ Excel مشتقة من صيغة يوم/شهر/سنة الحيّة (<c>clsFormat.DateDayMonthYearPattern</c>) عبر
    /// <see cref="ExportHelper.ResolveDateNumberFormat(string, string)"/>، مع fallback الصالح في هذا البيت
    /// إن غاب المفتاح وتعذّر تعيين افتراضيه.
    /// </summary>
    public static string DateFormat
        => ExportHelper.ResolveDateNumberFormat(clsFormat.DateDayMonthYearPattern, DefaultExcelDateFormat);

    private const double MinColumnWidth = 14;
    private const double MaxColumnWidth = 40;
    private const double ColumnWidthPadding = 6;

    // ── الألوان من ثيم النظام فقط (RULE-N54) ───────────────────────────────
    private static XLColor TitleBackColor => XLColor.FromColor(GreenThemeHelper.HeaderBackground);
    private static XLColor TitleForeColor => XLColor.FromColor(GreenThemeHelper.HeaderForeground);
    private static XLColor HeaderBackColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridHeaderColor));
    private static XLColor HeaderForeColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridHeaderTextColor));
    private static XLColor BorderColor => XLColor.FromColor(GreenThemeHelper.GridLine);
    private static XLColor ExampleBackColor => XLColor.FromColor(GreenThemeHelper.SelectionBack);
    private static XLColor CellBackColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridCellBackgroundColor));
    private static XLColor AlternateBackColor => XLColor.FromColor(GreenThemeHelper.GridAlternate);

    /// <summary>
    /// إعدادات الورقة الأساسية: اتجاه من اليمين إلى اليسار (RULE-N20) وخط <c>Tahoma</c> لكل الورقة (RULE-N21).
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    public static void ApplySheetDefaults(IXLWorksheet sheet)
    {
        ArgumentNullException.ThrowIfNull(sheet);

        sheet.RightToLeft = true;
        sheet.Style.Font.FontName = FontName;
    }

    /// <summary>
    /// يكتب صف عنوان/شرح مدموجاً عبر الأعمدة المطلوبة بخلفية خضراء ونص أبيض عريض مع التفاف النص وارتفاع مناسب.
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="rowNumber">رقم صف العنوان (1-based).</param>
    /// <param name="columnCount">عدد الأعمدة التي يُدمج عبرها العنوان.</param>
    /// <param name="text">نص العنوان/الشرح.</param>
    /// <param name="rowHeight">ارتفاع الصف بالبكسل.</param>
    public static void WriteTitleRow(IXLWorksheet sheet, int rowNumber, int columnCount, string text, double rowHeight = 52)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (columnCount < 1) return;

        var range = sheet.Range(rowNumber, 1, rowNumber, columnCount);
        if (columnCount > 1) range.Merge();

        sheet.Cell(rowNumber, 1).Value = text ?? string.Empty;

        range.Style.Font.Bold = true;
        range.Style.Font.FontColor = TitleForeColor;
        range.Style.Fill.BackgroundColor = TitleBackColor;
        range.Style.Alignment.WrapText = true;
        range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.OutsideBorderColor = BorderColor;

        sheet.Row(rowNumber).Height = rowHeight;
    }

    /// <summary>
    /// يكتب صف مثال كامل (قيم جاهزة للنسخ واللصق) بخلفية فاتحة مميّزة وإطار وخط مائل.
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="rowNumber">رقم صف المثال (1-based).</param>
    /// <param name="values">قيم الصف بالترتيب (تُكتب الرقمية رقماً حقيقياً).</param>
    /// <param name="rowHeight">ارتفاع الصف بالبكسل.</param>
    /// <param name="numberFormatsByColumn">خريطة (رقم العمود ← صيغة رقمية) اختيارية لعرض أرقام المثال.</param>
    public static void WriteExampleRow(
        IXLWorksheet sheet,
        int rowNumber,
        IReadOnlyList<object?> values,
        double rowHeight = 34,
        IReadOnlyDictionary<int, string>? numberFormatsByColumn = null)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(values);
        if (values.Count == 0) return;

        for (int i = 0; i < values.Count; i++)
            SetCellValue(sheet.Cell(rowNumber, i + 1), values[i]);

        var range = sheet.Range(rowNumber, 1, rowNumber, values.Count);

        range.Style.Font.Italic = true;
        range.Style.Fill.BackgroundColor = ExampleBackColor;
        range.Style.Alignment.WrapText = true;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.OutsideBorderColor = BorderColor;
        range.Style.Border.InsideBorderColor = BorderColor;

        if (numberFormatsByColumn is not null)
        {
            foreach (var (columnNumber, format) in numberFormatsByColumn)
            {
                if (columnNumber < 1 || columnNumber > values.Count) continue;
                if (string.IsNullOrWhiteSpace(format)) continue;

                sheet.Cell(rowNumber, columnNumber).Style.NumberFormat.Format = format;
            }
        }

        sheet.Row(rowNumber).Height = rowHeight;
    }

    /// <summary>
    /// يكتب صف رأس الأعمدة أخضرَ بنص أبيض عريض وحدود خضراء فاتحة وارتفاع مناسب، يضبط عروض الأعمدة
    /// من أطوال الرؤوس، ويُجمّد كل الصفوف من أول الورقة حتى صف الرأس (فيبقى الرأس ظاهراً عند التمرير).
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="rowNumber">رقم صف الرأس (1-based).</param>
    /// <param name="headers">نصوص رؤوس الأعمدة بالترتيب.</param>
    /// <param name="rowHeight">ارتفاع صف الرأس بالبكسل.</param>
    public static void WriteHeaderRow(IXLWorksheet sheet, int rowNumber, IReadOnlyList<string> headers, double rowHeight = 32)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(headers);
        if (headers.Count == 0) return;

        for (int i = 0; i < headers.Count; i++)
        {
            int columnNumber = i + 1;
            string header = headers[i] ?? string.Empty;

            sheet.Cell(rowNumber, columnNumber).Value = header;
            sheet.Column(columnNumber).Width =
                Math.Clamp(header.Length + ColumnWidthPadding, MinColumnWidth, MaxColumnWidth);
        }

        var range = sheet.Range(rowNumber, 1, rowNumber, headers.Count);

        range.Style.Font.Bold = true;
        range.Style.Font.FontColor = HeaderForeColor;
        range.Style.Fill.BackgroundColor = HeaderBackColor;
        range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        range.Style.Alignment.WrapText = true;
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.OutsideBorderColor = BorderColor;
        range.Style.Border.InsideBorderColor = BorderColor;

        sheet.Row(rowNumber).Height = rowHeight;
        sheet.SheetView.FreezeRows(rowNumber);
    }

    /// <summary>
    /// ينسّق منطقة البيانات الفارغة (المُعدّة للإدخال): حدود خضراء فاتحة، تلوين متبادل خفيف،
    /// وتنسيقات أرقام/تاريخ حسب العمود (رقم العمود 1-based ← صيغة Excel).
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="firstDataRow">أول صف بيانات (1-based).</param>
    /// <param name="lastDataRow">آخر صف بيانات (شامل).</param>
    /// <param name="columnCount">عدد الأعمدة.</param>
    /// <param name="numberFormatsByColumn">خريطة (رقم العمود ← صيغة رقمية) اختيارية.</param>
    public static void ApplyDataArea(
        IXLWorksheet sheet,
        int firstDataRow,
        int lastDataRow,
        int columnCount,
        IReadOnlyDictionary<int, string>? numberFormatsByColumn = null)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (columnCount < 1 || lastDataRow < firstDataRow) return;

        for (int row = firstDataRow; row <= lastDataRow; row++)
        {
            var range = sheet.Range(row, 1, row, columnCount);
            bool alternate = ((row - firstDataRow) % 2) != 0;

            range.Style.Fill.BackgroundColor = alternate ? AlternateBackColor : CellBackColor;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = BorderColor;
            range.Style.Border.InsideBorderColor = BorderColor;
        }

        if (numberFormatsByColumn is null) return;

        foreach (var (columnNumber, format) in numberFormatsByColumn)
        {
            if (columnNumber < 1 || columnNumber > columnCount) continue;
            if (string.IsNullOrWhiteSpace(format)) continue;

            sheet.Range(firstDataRow, columnNumber, lastDataRow, columnNumber)
                 .Style.NumberFormat.Format = format;
        }
    }

    /// <summary>
    /// يضيف ورقة «تعليمات» بعنوان أخضر وسطور مرقّمة (RTL · خط Tahoma · عمود عريض مع التفاف النص).
    /// </summary>
    /// <param name="workbook">المصنّف.</param>
    /// <param name="sheetName">اسم الورقة.</param>
    /// <param name="title">عنوان الورقة (أول صف).</param>
    /// <param name="lines">سطور التعليمات.</param>
    /// <returns>ورقة التعليمات المُنشأة.</returns>
    public static IXLWorksheet AddInstructionsSheet(IXLWorkbook workbook, string sheetName, string title, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(workbook);
        ArgumentNullException.ThrowIfNull(lines);

        var sheet = workbook.Worksheets.Add(sheetName);
        ApplySheetDefaults(sheet);

        sheet.Column(1).Width = 120;
        WriteTitleRow(sheet, 1, 1, title ?? string.Empty, 36);

        for (int i = 0; i < lines.Count; i++)
        {
            int rowNumber = i + 2;
            var cell = sheet.Cell(rowNumber, 1);

            cell.Value = lines[i] ?? string.Empty;
            cell.Style.Font.FontSize = 11;
            cell.Style.Alignment.WrapText = true;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        return sheet;
    }

    /// <summary>يكتب قيمة خلية بأمان: الرقم يُكتب رقماً حقيقياً والفراغ يبقى فراغاً.</summary>
    private static void SetCellValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                break;
            case string text:
                cell.Value = text;
                break;
            case decimal number:
                cell.Value = (double)number;
                break;
            case int number:
                cell.Value = (double)number;
                break;
            case short number:
                cell.Value = (double)number;
                break;
            case double number:
                cell.Value = number;
                break;
            case bool flag:
                cell.Value = flag;
                break;
            case DateTime date:
                cell.Value = date;
                break;
            default:
                cell.Value = value.ToString() ?? string.Empty;
                break;
        }
    }
}
