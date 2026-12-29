using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for exporting reports to Excel and PDF formats.
/// </summary>
public interface IReportExportService
{
    /// <summary>
    /// Exports a list of report data to Excel using ClosedXML.
    /// </summary>
    Result<ReportExportResult> ExportToExcel<T>(
        string reportName,
        List<T> data,
        Dictionary<string, string>? columnHeaders = null);

    /// <summary>
    /// Exports report data to PDF using QuestPDF.
    /// </summary>
    Result<ReportExportResult> ExportToPdf(
        string reportName,
        System.Data.DataTable data,
        string title);

    /// <summary>
    /// Unified export endpoint that routes by report type.
    /// Accepts a report type identifier, target format, and optional filters.
    /// Delegates to the appropriate data-fetching service and export method.
    /// </summary>
    Result<ReportExportResult> Export(
        string reportType,
        string format,
        Dictionary<string, string>? filters = null,
        string? reportName = null);
}
