using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using System.Data;
using System.Globalization;
using System.Text;

namespace SalesSystem.DataAccess.Services;

/// <summary>
/// Service for exporting reports to Excel and PDF formats.
/// Uses ClosedXML for Excel generation and QuestPDF for PDF generation.
/// </summary>
public class ReportExportService : IReportExportService
{
    private readonly ILogger<ReportExportService> _logger;

    public ReportExportService(ILogger<ReportExportService> logger)
    {
        _logger = logger;
    }

    public async Task<Result<ReportExportResult>> ExportToExcelAsync<T>(
        string reportName,
        List<T> data,
        Dictionary<string, string>? columnHeaders = null,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Exporting report {ReportName} to Excel with {Count} rows", reportName, data?.Count ?? 0);

            if (data == null || data.Count == 0)
                return Result<ReportExportResult>.Failure("لا توجد بيانات للتصدير");

            ct.ThrowIfCancellationRequested();

            var dataTable = BuildExcelDataTable(data, columnHeaders);

            using var workbook = new ClosedXML.Excel.XLWorkbook();
            // Minor #8c: اسم الورقة مُنقّى ومقتطع إلى 31 حرفاً (حد Excel) — لا يُمرَّر مدخل المستخدم خاماً
            var worksheet = workbook.Worksheets.Add(SanitizeSheetName(reportName));

            // Set RTL direction for Arabic support
            worksheet.RightToLeft = true;

            // Add data starting from row 1
            worksheet.Cell(1, 1).InsertTable(dataTable);

            // Style the header row
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            headerRow.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1a73e8");
            headerRow.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

            // Style data rows
            var dataRange = worksheet.RangeUsed();
            if (dataRange != null)
            {
                var dataRows = dataRange.RowsUsed(r => r.RowNumber() > 1);
                foreach (var row in dataRows)
                {
                    row.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Right;
                    if (row.RowNumber() % 2 == 0)
                        row.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#f5f5f5");
                }
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var fileContent = stream.ToArray();

            var fileName = $"{SanitizeFileName(reportName)}_{DateTime.Now:yyyyMMdd}.xlsx";

            _logger.LogInformation("Excel export completed: {FileName}, {Size} bytes", fileName, fileContent.Length);

            return Result<ReportExportResult>.Success(new ReportExportResult(
                fileContent,
                fileName,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            ));
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Excel export cancelled for {ReportName}", reportName);
            return Result<ReportExportResult>.Failure("تم إلغاء عملية التصدير");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting report {ReportName} to Excel", reportName);
            return Result<ReportExportResult>.Failure("حدث خطأ أثناء تصدير التقرير إلى Excel");
        }
    }

    public async Task<Result<ReportExportResult>> ExportToPdfAsync(
        string reportName,
        DataTable data,
        string title,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Exporting report {ReportName} to PDF with {Count} rows", reportName, data?.Rows?.Count ?? 0);

            if (data == null || data.Rows.Count == 0)
                return Result<ReportExportResult>.Failure("لا توجد بيانات للتصدير");

            ct.ThrowIfCancellationRequested();

            var document = BuildPdfDocument(reportName, data, title);

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            var fileContent = stream.ToArray();

            var fileName = $"{SanitizeFileName(reportName)}_{DateTime.Now:yyyyMMdd}.pdf";

            _logger.LogInformation("PDF export completed: {FileName}, {Size} bytes", fileName, fileContent.Length);

            return Result<ReportExportResult>.Success(new ReportExportResult(
                fileContent,
                fileName,
                "application/pdf"
            ));
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("PDF export cancelled for {ReportName}", reportName);
            return Result<ReportExportResult>.Failure("تم إلغاء عملية التصدير");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting report {ReportName} to PDF", reportName);
            return Result<ReportExportResult>.Failure("حدث خطأ أثناء تصدير التقرير إلى PDF");
        }
    }

    private static IDocument BuildPdfDocument(string reportName, DataTable data, string title)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().AlignCenter().Text(title).FontSize(16).Bold();

                page.Content().ExtendVertical().Element(c =>
                {
                    var columns = data.Columns.Cast<DataColumn>().ToList();
                    c.Table(table =>
                    {
                        // Define columns
                        foreach (var _ in columns)
                        {
                            table.ColumnsDefinition(x => x.RelativeColumn());
                        }

                        // Header row
                        table.Header(header =>
                        {
                            foreach (var col in columns)
                            {
                                header.Cell().Border(0.5f).Padding(3).AlignCenter().Text(col.ColumnName).Bold();
                            }
                        });

                        // Data rows
                        foreach (DataRow row in data.Rows)
                        {
                            for (int i = 0; i < columns.Count; i++)
                            {
                                var value = row[columns[i]];
                                table.Cell().Border(0.5f).Padding(3).AlignRight().Text(value?.ToString() ?? "");
                            }
                        }
                    });
                });

                page.Footer().Element(c => c
                    .PaddingTop(10)
                    .Row(row =>
                    {
                        row.RelativeItem().Text($"تم التصدير في: {DateTime.Now:yyyy/MM/dd HH:mm}");
                        row.RelativeItem().AlignRight().Text(reportName);
                    })
                );
            });
        });
    }

    /// <summary>
    /// نقطة التصدير الموحّدة (F-24/F-25): بناة التقارير السابقة كانت تُخرج أعمدة/صفوف فلاتر فقط
    /// بلا أي صف بيانات حقيقي، و«الأرباح والخسائر» كانت تكتب خمسة صفوف صفرية ثابتة.
    /// طبقة DataAccess لا تستدعي Business، فيُرفض الطلب برسالة عربية واضحة بدل توليد ملف فارغ/مضلل.
    /// (لا مستدعٍ لـ ExportAsync في المستودع — الشاشات تُصدّر شبكتها من شاشة التقرير عبر ExportHelper.)
    /// </summary>
    public Task<Result<ReportExportResult>> ExportAsync(
        string reportType,
        string format,
        Dictionary<string, string>? filters = null,
        string? reportName = null,
        CancellationToken ct = default)
    {
        if (ct.IsCancellationRequested)
            return Task.FromResult(Result<ReportExportResult>.Failure("تم إلغاء عملية التصدير"));

        _logger.LogWarning(
            "Unified export rejected: report type '{ReportType}' has no bound data source (format: {Format})",
            reportType, format);

        return Task.FromResult(Result<ReportExportResult>.Failure(
            "تصدير هذا التقرير غير متاح — استخدم شاشة التقرير"));
    }

    // ══════════════════════════════════════════════════════
    //  Excel DataTable helpers
    // ══════════════════════════════════════════════════════

    /// <summary>
    /// F-24: يبني جدول Excel من البيانات. صفوف <see cref="Dictionary{TKey, TValue}"/> تُبنى من مفاتيحها
    /// مباشرة — لأن <c>ToDataTable</c> كان يعكس خصائص <c>Dictionary</c> (Keys/Values/Count) بدل مفاتيح الصف.
    /// بقية الأنواع تمرّ عبر <see cref="ReportDataTableHelper.ToDataTable{T}"/>.
    /// </summary>
    private static DataTable BuildExcelDataTable<T>(List<T> data, Dictionary<string, string>? columnHeaders)
    {
        // Minor #8a: فحص واحد آمن يغطي Dictionary<string, object?> وDictionary<string, object>
        // وIDictionary/IReadOnlyDictionary (نفس النوع وقت التشغيل بعد محو تعليقات nullability)
        if (data.Count > 0 && data.All(item => item is IEnumerable<KeyValuePair<string, object?>>))
        {
            var dictionaryRows = data
                .Select(item => ((IEnumerable<KeyValuePair<string, object?>>)item!)
                    .ToDictionary(kv => kv.Key, kv => kv.Value))
                .ToList();

            return BuildDictionaryTable(dictionaryRows, columnHeaders);
        }

        return data.ToDataTable(columnHeaders);
    }

    private static DataTable BuildDictionaryTable(
        List<Dictionary<string, object?>> rows,
        Dictionary<string, string>? columnHeaders)
    {
        var table = new DataTable();

        // ترتيب الأعمدة: مفاتيح columnHeaders المطابقة أولاً ثم ما بقي من مفاتيح الصفوف
        var keys = new List<string>();
        if (columnHeaders != null)
        {
            foreach (var key in columnHeaders.Keys)
            {
                if (rows.Any(r => r.ContainsKey(key)) && !keys.Contains(key))
                    keys.Add(key);
            }
        }

        foreach (var row in rows)
        {
            foreach (var key in row.Keys)
            {
                if (!keys.Contains(key))
                    keys.Add(key);
            }
        }

        // Minor #8b: أسماء أعمدة فريدة — لا DuplicateNameException عند تكرار اسم العرض
        var headersByKey = new Dictionary<string, string>();
        var usedHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in keys)
        {
            var header = GetColumnHeader(columnHeaders, key);
            if (string.IsNullOrWhiteSpace(header)) header = key;

            var uniqueHeader = header;
            var suffix = 2;
            while (!usedHeaders.Add(uniqueHeader))
            {
                uniqueHeader = $"{header}_{suffix}";
                suffix++;
            }

            headersByKey[key] = uniqueHeader;
            table.Columns.Add(uniqueHeader, InferColumnType(rows, key));
        }

        foreach (var row in rows)
        {
            var dataRow = table.NewRow();
            foreach (var key in keys)
            {
                var header = headersByKey[key];
                var value = row.TryGetValue(key, out var cellValue) ? cellValue : null;
                dataRow[header] = ConvertCellValue(value, table.Columns[header]!.DataType);
            }
            table.Rows.Add(dataRow);
        }

        return table;
    }

    private static string GetColumnHeader(Dictionary<string, string>? columnHeaders, string key)
        => columnHeaders != null && columnHeaders.TryGetValue(key, out var displayName) ? displayName : key;

    private static Type InferColumnType(List<Dictionary<string, object?>> rows, string key)
    {
        Type? inferred = null;

        foreach (var row in rows)
        {
            if (!row.TryGetValue(key, out var value) || value is null || value is DBNull)
                continue;

            var valueType = value.GetType();
            if (valueType == typeof(decimal) || valueType == typeof(int) || valueType == typeof(long)
                || valueType == typeof(short) || valueType == typeof(byte) || valueType == typeof(float)
                || valueType == typeof(double))
            {
                valueType = typeof(decimal);
            }

            if (inferred == null) inferred = valueType;
            else if (inferred != valueType) return typeof(string);
        }

        return inferred ?? typeof(string);
    }

    private static object ConvertCellValue(object? value, Type columnType)
    {
        if (value is null || value is DBNull) return DBNull.Value;

        if (columnType == typeof(decimal))
        {
            switch (value)
            {
                case decimal dec: return dec;
                case int i: return (decimal)i;
                case long l: return (decimal)l;
                case short s: return (decimal)s;
                case byte by: return (decimal)by;
                case double d: return (decimal)d;
                case float f: return (decimal)f;
            }

            // Minor #7: عند فشل التحويل يُعاد DBNull.Value — إعادة النص تُرمي ArgumentException عند إسناده لعمود مُنمّط
            var text = value.ToString();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
                return parsed;
            return DBNull.Value;
        }

        if (columnType == typeof(DateTime))
        {
            if (value is DateTime dt) return dt;
            if (DateTime.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                return parsedDate;
            return DBNull.Value;
        }

        if (columnType == typeof(bool))
        {
            if (value is bool b) return b;
            if (bool.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var parsedBool))
                return parsedBool;
            return DBNull.Value;
        }

        return value.ToString() ?? string.Empty;
    }

    /// <summary>Minor #8c: اسم ورقة Excel — مُنقّى عبر <see cref="SanitizeFileName"/> ومقتطع إلى 31 حرفاً (حد Excel).</summary>
    private static string SanitizeSheetName(string name)
    {
        var sanitized = SanitizeFileName(name)
            .Replace('[', '_')
            .Replace(']', '_');

        if (string.IsNullOrWhiteSpace(sanitized))
            return "Report";

        return sanitized.Length > 31 ? sanitized[..31].Trim() : sanitized;
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = new StringBuilder(name.Length);
        foreach (var c in name)
        {
            sanitized.Append(invalid.Contains(c) ? '_' : c);
        }
        return sanitized.ToString().Trim();
    }
}
