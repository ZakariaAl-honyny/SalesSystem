using ClosedXML.Excel;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لتنسيق قوالب Excel الخضراء المشتركة بين شاشات الاستيراد/التنزيل
/// (<c>RULE-N169</c>…<c>RULE-N172</c>): اتجاه RTL وخط Tahoma على الورقة · صف عنوان/شرح مدموج ·
/// صف رأس أعمدة أخضر مُجمَّد · صف مثال مميّز · منطقة بيانات بحدود وتلوين متبادل خفيف وتنسيقات
/// أرقام/تاريخ حسب الأعمدة · ورقة «تعليمات» بعنوان وسطور.
/// <para>
/// كل الألوان تُقرأ **حيّة** عند كل تنزيل قالب من لوحة ألوان النظام (<see cref="GreenThemeHelper"/> و<see cref="ThemePalette"/>)
/// — خصائص معبَّرة لا حقول cached — وتُحوَّل إلى <see cref="XLColor"/>؛ لا قيمة لون حرفية في هذا الملف (<c>RULE-N112</c>/<c>RULE-N54</c>).
/// الشاشات تستهلك هذه الدوال ولا تكرّر التنسيق.
/// </para>
/// </summary>
public static class ExcelTemplateStyleHelper
{
    /// <summary>خط الورقة الموحّد (RULE-N21).</summary>
    public const string FontName = "Tahoma";

    /// <summary>حجم خط جسم الورقة الموحّد — قالب مضغوط قابل للعرض بلا تمرير أفقي (ISS-015).</summary>
    public const double BodyFontSize = 10;

    /// <summary>حجم خط ورقة «التعليمات» = خط الجسم + 1 (RULE-N169 — لا رقم حرفي في الشيت).</summary>
    public const double InstructionsFontSize = BodyFontSize + 1;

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

    // قالب مضغوط (ISS-015): كل أعمدة القالبين بعرض ثابت 14 وحدة فيظهر نص المثال
    // الكامل («مثال — عدّل الاسم قبل الاستيراد») على سطرين داخل ارتفاع 34 بلا قصّ.
    // حساب العرض: أقصى مجموع — قالب الأصناف (14 عموداً): 14×14 = 196 وحدة ≈ 196×7 + 14×5 = 1442px عند 100%
    // ← ≈1226px عند الزوم 85% (داخل ~1300px المتاح على شاشة 1366 بعد خصم إطار النافذة) — بلا تمرير أفقي.
    // وقالب الأرصدة الافتتاحية (12 عموداً): 12×14 = 168 وحدة ≈ 168×7 + 12×5 = 1236px عند 100% ← ≈1051px عند 85%.
    private const double MinColumnWidth = 14;

    // ── الألوان من ثيم النظام فقط (RULE-N54 · RULE-N54a) ───────────────────
    // تُقرأ **حيّة** عند كل تنزيل قالب من إعدادات «ألوان النظام» (ThemePalette) —
    // خصائص معبَّرة لا حقول cached — فتغيير اللوحة يسري على القالب التالي بلا إعادة بناء.
    private static XLColor TitleBackColor => XLColor.FromColor(GreenThemeHelper.HeaderBackground);
    private static XLColor TitleForeColor => XLColor.FromColor(GreenThemeHelper.HeaderForeground);
    private static XLColor HeaderBackColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridHeaderColor));
    private static XLColor HeaderForeColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridHeaderTextColor));
    private static XLColor BorderColor => XLColor.FromColor(GreenThemeHelper.GridLine);
    private static XLColor ExampleBackColor => XLColor.FromColor(GreenThemeHelper.SelectionBack);
    private static XLColor CellBackColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridCellBackgroundColor));
    private static XLColor AlternateBackColor => XLColor.FromColor(GreenThemeHelper.GridAlternate);
    private static XLColor BodyTextColor => XLColor.FromColor(ThemePalette.Get(ThemePalette.GridCellTextColor));
    private static XLColor TabColor => XLColor.FromColor(GreenThemeHelper.HeaderBackground);

    /// <summary>
    /// إعدادات الورقة الأساسية: اتجاه من اليمين إلى اليسار (RULE-N20) وخط <c>Tahoma</c> لكل الورقة
    /// (RULE-N21) ولون نص الجسم الحي من اللوحة (RULE-N54a) ولون تبويب الورقة الحي من شريط العنوان.
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    public static void ApplySheetDefaults(IXLWorksheet sheet)
    {
        ArgumentNullException.ThrowIfNull(sheet);

        sheet.RightToLeft = true;
        sheet.Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;
        sheet.Style.Font.FontName = FontName;
        sheet.Style.Font.FontSize = BodyFontSize;
        sheet.Style.Font.FontColor = BodyTextColor;
        sheet.SheetView.ZoomScale = 85;
        sheet.TabColor = TabColor;
    }

    /// <summary>
    /// يكتب صف عنوان/شرح مدموجاً عبر الأعمدة المطلوبة بخلفية خضراء ونص أبيض عريض مع التفاف النص وارتفاع مناسب.
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="rowNumber">رقم صف العنوان (1-based).</param>
    /// <param name="columnCount">عدد الأعمدة التي يُدمج عبرها العنوان.</param>
    /// <param name="text">نص العنوان/الشرح.</param>
    /// <param name="rowHeight">ارتفاع الصف بالبكسل.</param>
    public static void WriteTitleRow(IXLWorksheet sheet, int rowNumber, int columnCount, string text, double rowHeight = 34)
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
    /// يكتب صف رأس الأعمدة أخضرَ بنص أبيض عريض وحدود خضراء فاتحة وارتفاع مناسب، ويضبط لكل عمود عرضاً
    /// ثابتاً مضغوطاً <c>MinColumnWidth</c> (ISS-015)، ويُجمّد كل الصفوف من أول الورقة حتى صف الرأس
    /// (فيبقى الرأس ظاهراً عند التمرير).
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="rowNumber">رقم صف الرأس (1-based).</param>
    /// <param name="headers">نصوص رؤوس الأعمدة بالترتيب.</param>
    /// <param name="rowHeight">ارتفاع صف الرأس بالبكسل.</param>
    public static void WriteHeaderRow(IXLWorksheet sheet, int rowNumber, IReadOnlyList<string> headers, double rowHeight = 30)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentNullException.ThrowIfNull(headers);
        if (headers.Count == 0) return;

        for (int i = 0; i < headers.Count; i++)
        {
            int columnNumber = i + 1;
            string header = headers[i] ?? string.Empty;

            sheet.Cell(rowNumber, columnNumber).Value = header;
            sheet.Column(columnNumber).Width = MinColumnWidth;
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

        // عرض مضغوط (85 وحدة ≈ 600 بكسل) — ISS-015.
        sheet.Column(1).Width = 85;
        WriteTitleRow(sheet, 1, 1, title ?? string.Empty, 36);

        for (int i = 0; i < lines.Count; i++)
        {
            int rowNumber = i + 2;
            string text = lines[i] ?? string.Empty;
            var cell = sheet.Cell(rowNumber, 1);

            cell.Value = text;
            cell.Style.Font.FontSize = InstructionsFontSize;
            cell.Style.Font.FontColor = BodyTextColor; // احتياطاً لتوريث لون الجسم الحي (RULE-N54a)
            cell.Style.Fill.BackgroundColor = i % 2 != 0 ? AlternateBackColor : CellBackColor;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            cell.Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;
            cell.Style.Alignment.WrapText = true;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = BorderColor;
            cell.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.InsideBorderColor = BorderColor;

            // ارتفاع مناسب للسطر الملتف: ~60 حرفاً في السطر لعرض العمود 85 (خط 11).
            int wrappedLines = Math.Max(1, (int)Math.Ceiling(text.Length / 60.0));
            sheet.Row(rowNumber).Height = Math.Max(24, wrappedLines * 17 + 7);
        }

        return sheet;
    }

    /// <summary>
    /// يضيف ورقة «القيم المتاحة»: جدول مرجعي لكل عمود (العمود · إلزامي؟ · القيم المتاحة/الصيغة المقبولة ·
    /// مثال صحيح · أخطاء تُرفض) ثم قائمتي التصنيفات والوحدات المسجّلتين حالياً في النظام وملاحظة الختام.
    /// كل الألوان تُقرأ **حيّة** من لوحة ألوان النظام (<c>RULE-N54</c> / <c>RULE-N54a</c> / <c>RULE-N169</c>).
    /// </summary>
    /// <param name="workbook">المصنّف.</param>
    /// <param name="sheetName">اسم الورقة.</param>
    /// <param name="title">عنوان الورقة (الصف 1).</param>
    /// <param name="rows">صفوف الدليل: العمود · إلزامي؟ · القيم المتاحة/الصيغة المقبولة · مثال صحيح · أخطاء تُرفض.</param>
    /// <param name="registeredCategories">أسماء التصنيفات المسجلة حالياً (قد تكون فارغة/غير ممرّرة).</param>
    /// <param name="registeredUnits">أسماء الوحدات المسجلة حالياً (قد تكون فارغة/غير ممرّرة).</param>
    /// <param name="categoryRows">نطاق صفوف أسماء التصنيفات في العمود A (يساوي <c>FirstRow &gt; LastRow</c> أو <c>FirstRow = 0</c> عند غيابها).</param>
    /// <param name="unitRows">نطاق صفوف أسماء الوحدات في العمود A (يساوي <c>FirstRow &gt; LastRow</c> أو <c>FirstRow = 0</c> عند غيابها).</param>
    /// <returns>ورقة «القيم المتاحة» المُنشأة.</returns>
    public static IXLWorksheet AddAllowedValuesSheet(
        IXLWorkbook workbook,
        string sheetName,
        string title,
        IReadOnlyList<(string Column, string Required, string AllowedValues, string Example, string Rejects)> rows,
        IReadOnlyList<string>? registeredCategories,
        IReadOnlyList<string>? registeredUnits,
        out (int FirstRow, int LastRow) categoryRows,
        out (int FirstRow, int LastRow) unitRows)
    {
        ArgumentNullException.ThrowIfNull(workbook);
        ArgumentNullException.ThrowIfNull(rows);

        const int columnCount = 5;

        var sheet = workbook.Worksheets.Add(sheetName);
        ApplySheetDefaults(sheet);

        // الصف 1 — العنوان الأخضر المدموج عبر الأعمدة الخمسة.
        WriteTitleRow(sheet, 1, columnCount, title ?? string.Empty, 36);

        // الصف 2 — رؤوس الجدول (تُجمّد مع العنوان عند التمرير).
        WriteHeaderRow(sheet, 2,
            new[] { "العمود", "إلزامي؟", "القيم المتاحة / الصيغة المقبولة", "مثال صحيح", "أخطاء تُرفض" });

        // عروض الأعمدة بعد صف الرؤوس — تتجاوز العرض الثابت المضغوط MinColumnWidth لأن هذه ورقة دليل.
        double[] columnWidths = { 18, 11, 34, 18, 30 };
        for (int i = 0; i < columnWidths.Length; i++)
            sheet.Column(i + 1).Width = columnWidths[i];

        // صفوف الدليل (من الصف 3).
        int rowNumber = 3;
        for (int i = 0; i < rows.Count; i++)
        {
            var item = rows[i];
            var range = sheet.Range(rowNumber, 1, rowNumber, columnCount);

            sheet.Cell(rowNumber, 1).Value = item.Column ?? string.Empty;
            sheet.Cell(rowNumber, 2).Value = item.Required ?? string.Empty;
            sheet.Cell(rowNumber, 3).Value = item.AllowedValues ?? string.Empty;
            sheet.Cell(rowNumber, 4).Value = item.Example ?? string.Empty;
            sheet.Cell(rowNumber, 5).Value = item.Rejects ?? string.Empty;

            range.Style.Fill.BackgroundColor = i % 2 != 0 ? AlternateBackColor : CellBackColor;
            range.Style.Alignment.WrapText = true;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = BorderColor;
            range.Style.Border.InsideBorderColor = BorderColor;

            rowNumber++;
        }

        if (rows.Count == 0)
        {
            var emptyCell = sheet.Cell(rowNumber, 1);
            emptyCell.Value = "لا توجد بنود إدخال لهذا القالب.";
            emptyCell.Style.Font.Italic = true;
            emptyCell.Style.Alignment.WrapText = true;
            rowNumber++;
        }

        // صف فارغ ثم قسم التصنيفات المسجلة (يُعاد نطاق صفوف الأسماء لربط القوائم المنسدلة به).
        rowNumber++;
        var categorySection = WriteAllowedListSection(sheet, rowNumber, columnCount,
            "التصنيفات المسجلة حالياً في النظام", registeredCategories, "لا توجد تصنيفات مسجلة حالياً");
        rowNumber = categorySection.NextRow;
        categoryRows = (categorySection.FirstNameRow, categorySection.LastNameRow);

        // صف فارغ ثم قسم الوحدات المسجلة.
        rowNumber++;
        var unitSection = WriteAllowedListSection(sheet, rowNumber, columnCount,
            "الوحدات المسجلة حالياً في النظام", registeredUnits, "لا توجد وحدات مسجلة حالياً");
        rowNumber = unitSection.NextRow;
        unitRows = (unitSection.FirstNameRow, unitSection.LastNameRow);

        // الملاحظة الختامية.
        rowNumber++;
        var noteRange = sheet.Range(rowNumber, 1, rowNumber, columnCount);
        noteRange.Merge();
        sheet.Cell(rowNumber, 1).Value =
            "هذه القوائم كما هي في النظام لحظة تنزيل القالب — أعد تنزيل القالب بعد أي إضافة.";
        noteRange.Style.Font.Italic = true;
        noteRange.Style.Alignment.WrapText = true;
        noteRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        noteRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        noteRange.Style.Border.OutsideBorderColor = BorderColor;
        sheet.Row(rowNumber).Height = 26;

        return sheet;
    }

    /// <summary>
    /// أسماء غير فارغة ومقتطعة (Trim) وبلا تكرار (بلا حساسية لحالة الأحرف) مع الحفاظ على الترتيب —
    /// البيت الواحد لقوائم ورقة «القيم المتاحة» (<c>RULE-N169</c>…<c>RULE-N172</c>).
    /// </summary>
    /// <param name="names">الأسماء الخام (قد تحتوي null/فراغ/مكرراً).</param>
    /// <returns>قائمة الأسماء النظيفة بالترتيب الأول للظهور.</returns>
    public static List<string> DistinctLookupNames(IEnumerable<string?>? names)
    {
        var result = new List<string>();
        if (names is null) return result;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string? raw in names)
        {
            string name = (raw ?? string.Empty).Trim();
            if (name.Length == 0) continue;
            if (seen.Add(name)) result.Add(name);
        }

        return result;
    }

    /// <summary>
    /// يضبط قائمة منسدلة «نعم/لا» (Excel Data Validation) على نطاق العمود المحدد
    /// مع رسالة خطأ عربية تمنع أي قيمة أخرى. <c>lastRow &lt; firstRow</c> أو <c>columnNumber &lt; 1</c> ⇒ تجاهل بهدوء.
    /// </summary>
    /// <param name="sheet">الورقة الهدف.</param>
    /// <param name="firstRow">أول صف في النطاق (1-based).</param>
    /// <param name="lastRow">آخر صف في النطاق (شامل).</param>
    /// <param name="columnNumber">رقم العمود (1-based).</param>
    /// <param name="inputTitle">عنوان رسالة الإدخال (افتراضياً «الصنف ينتهي؟» — قالب الأصناف).</param>
    public static void ApplyYesNoListValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        string inputTitle = "الصنف ينتهي؟")
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (columnNumber < 1 || lastRow < firstRow) return;

        var dv = sheet.Range(firstRow, columnNumber, lastRow, columnNumber).CreateDataValidation();
        dv.IgnoreBlanks = true;
        dv.List("\"نعم,لا\"");
        dv.InCellDropdown = true;
        dv.ShowErrorMessage = true;
        dv.ErrorStyle = XLErrorStyle.Stop;
        dv.ErrorTitle = "قيمة غير صالحة";
        dv.ErrorMessage = "اختر «نعم» أو «لا» فقط من القائمة المنسدلة.";
        dv.ShowInputMessage = true;
        dv.InputTitle = inputTitle;
        dv.InputMessage = "اختر نعم أو لا من القائمة.";
    }

    /// <summary>قسم قائمة أسماء (عنوان عريض ثم اسم في كل صف) داخل ورقة «القيم المتاحة». يُرجع الصف التالي ونطاق صفوف الأسماء.</summary>
    private static (int NextRow, int FirstNameRow, int LastNameRow) WriteAllowedListSection(
        IXLWorksheet sheet,
        int startRow,
        int columnCount,
        string heading,
        IReadOnlyList<string>? names,
        string emptyText)
    {
        int rowNumber = startRow;

        sheet.Cell(rowNumber, 1).Value = heading;
        var headingRange = sheet.Range(rowNumber, 1, rowNumber, columnCount);
        if (columnCount > 1) headingRange.Merge();
        headingRange.Style.Font.Bold = true;
        headingRange.Style.Fill.BackgroundColor = ExampleBackColor;
        headingRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        headingRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        headingRange.Style.Border.OutsideBorderColor = BorderColor;
        sheet.Row(rowNumber).Height = 26;
        rowNumber++;

        int firstNameRow = 0;
        int lastNameRow = -1;
        if (names is not null)
        {
            for (int i = 0; i < names.Count; i++)
            {
                string name = (names[i] ?? string.Empty).Trim();
                if (name.Length == 0) continue;

                var cell = sheet.Cell(rowNumber, 1);
                cell.Value = name;
                cell.Style.Alignment.WrapText = true;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = BorderColor;
                if (i % 2 != 0) cell.Style.Fill.BackgroundColor = AlternateBackColor;

                if (firstNameRow == 0) firstNameRow = rowNumber;
                lastNameRow = rowNumber;
                rowNumber++;
            }
        }

        if (lastNameRow < firstNameRow)
        {
            var emptyCell = sheet.Cell(rowNumber, 1);
            emptyCell.Value = emptyText;
            emptyCell.Style.Font.Italic = true;
            emptyCell.Style.Alignment.WrapText = true;
            rowNumber++;
        }

        return (rowNumber, firstNameRow, lastNameRow);
    }

    // ── التحقق من إدخال قوالب Excel (Data Validation) — بيت واحد للقالبين ─────

    /// <summary>إن كان النطاق غير صالح (صف/عمود أقل من 1 أو آخر صف قبل أوله) فلا تحقق.</summary>
    private static bool IsValidValidationRange(int firstRow, int lastRow, int columnNumber)
        => columnNumber >= 1 && firstRow >= 1 && lastRow >= firstRow;

    /// <summary>إعداد مشترك لأي تحقق إدخال: الخلايا الفارغة مسموحة + إيقاف + رسالة خطأ عربية + رسالة إدخال اختيارية.</summary>
    private static IXLDataValidation CreateInputValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        string errorMessage,
        string inputTitle,
        string inputMessage)
    {
        var dv = sheet.Range(firstRow, columnNumber, lastRow, columnNumber).CreateDataValidation();
        dv.IgnoreBlanks = true;
        dv.ShowErrorMessage = true;
        dv.ErrorStyle = XLErrorStyle.Stop;
        dv.ErrorTitle = "قيمة غير صالحة";
        dv.ErrorMessage = errorMessage;

        if (!string.IsNullOrWhiteSpace(inputMessage))
        {
            dv.ShowInputMessage = true;
            dv.InputTitle = inputTitle;
            dv.InputMessage = inputMessage;
        }

        return dv;
    }

    /// <summary>تحقق رقم عشري ≥ 0 (الخلايا الفارغة مسموحة). نطاق غير صالح ⇒ تجاهل بهدوء.</summary>
    public static void ApplyDecimalAtLeastZeroValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        string errorMessage,
        string inputTitle,
        string inputMessage)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (!IsValidValidationRange(firstRow, lastRow, columnNumber)) return;

        var dv = CreateInputValidation(sheet, firstRow, lastRow, columnNumber, errorMessage, inputTitle, inputMessage);
        dv.AllowedValues = XLAllowedValues.Decimal;
        dv.Operator = XLOperator.Between;
        dv.MinValue = "0";
        dv.MaxValue = "999999999999999";
    }

    /// <summary>تحقق عدد صحيح بين حدّين (الخلايا الفارغة مسموحة). نطاق غير صالح ⇒ تجاهل بهدوء.</summary>
    public static void ApplyWholeNumberRangeValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        int minValue,
        int maxValue,
        string errorMessage,
        string inputTitle,
        string inputMessage)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (!IsValidValidationRange(firstRow, lastRow, columnNumber)) return;

        var dv = CreateInputValidation(sheet, firstRow, lastRow, columnNumber, errorMessage, inputTitle, inputMessage);
        dv.AllowedValues = XLAllowedValues.WholeNumber;
        dv.Operator = XLOperator.Between;
        dv.MinValue = minValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
        dv.MaxValue = maxValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>تحقق من نوع تاريخ صالح (بين 1900 و2999) — الخلايا الفارغة مسموحة. نطاق غير صالح ⇒ تجاهل بهدوء.</summary>
    public static void ApplyDateValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        string errorMessage,
        string inputTitle,
        string inputMessage)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (!IsValidValidationRange(firstRow, lastRow, columnNumber)) return;

        var dv = CreateInputValidation(sheet, firstRow, lastRow, columnNumber, errorMessage, inputTitle, inputMessage);
        dv.AllowedValues = XLAllowedValues.Date;
        dv.Operator = XLOperator.Between;
        // أرقام Excel التسلسلية للتاريخين 1900-01-01 (=1) و9999-12-31 (=2958465) — أي تاريخ صالح يُقبل.
        dv.MinValue = "1";
        dv.MaxValue = "2958465";
    }

    /// <summary>
    /// قائمة منسدلة مصدرها عمود أسماء في ورقة «القيم المتاحة» (عمود A من <paramref name="listFirstRow"/> إلى
    /// <paramref name="listLastRow"/>). القائمة الفارغة/غير الصالحة ⇒ تجاهل بهدوء (لا Validation).
    /// </summary>
    public static void ApplyListFromSheetValidation(
        IXLWorksheet sheet,
        int firstRow,
        int lastRow,
        int columnNumber,
        string listSheetName,
        int listFirstRow,
        int listLastRow,
        string errorMessage,
        string inputTitle,
        string inputMessage)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        if (!IsValidValidationRange(firstRow, lastRow, columnNumber)) return;
        if (listFirstRow < 1 || listLastRow < listFirstRow || string.IsNullOrWhiteSpace(listSheetName)) return;

        var dv = CreateInputValidation(sheet, firstRow, lastRow, columnNumber, errorMessage, inputTitle, inputMessage);
        string quotedSheetName = listSheetName.Replace("'", "''");
        dv.List($"'{quotedSheetName}'!$A${listFirstRow}:$A${listLastRow}");
        dv.InCellDropdown = true;
    }

    // ── حماية الورقة (Sheet Protection) — بيت واحد للقالبين ─────────────────────

    /// <summary>
    /// يحمي الورقة كاملة للقراءة فقط مع فتح نطاق إدخال مستطيل واحد (<c>Locked = false</c>) ثم <c>Protect()</c>.
    /// عند تمرير نطاق غير صالح تُقفل الورقة كاملة (للقراءة فقط) — تُستدعى **بعد** كل الكتابة والتنسيق والتحقق.
    /// </summary>
    public static void ProtectSheetWithEditableRange(
        IXLWorksheet sheet,
        int firstEditableRow,
        int lastEditableRow,
        int firstEditableColumn,
        int lastEditableColumn)
    {
        ArgumentNullException.ThrowIfNull(sheet);

        bool hasEditableRange =
            firstEditableRow >= 1 && firstEditableColumn >= 1 &&
            lastEditableRow >= firstEditableRow && lastEditableColumn >= firstEditableColumn;

        if (hasEditableRange)
        {
            sheet.Range(firstEditableRow, firstEditableColumn, lastEditableRow, lastEditableColumn)
                 .Style.Protection.Locked = false;
        }

        sheet.Protect();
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
