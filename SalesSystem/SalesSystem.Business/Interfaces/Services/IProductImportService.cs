using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for importing products in bulk from Excel data.
/// The Desktop client parses the Excel file using ClosedXML and passes
/// the rows (List&lt;ProductImportRowDto&gt;) in-process for validation and persistence.
/// </summary>
public interface IProductImportService
{
    /// <summary>
    /// Validates the imported rows without making any database changes.
    /// Returns preview results including per-row errors.
    /// </summary>
    Result<ProductImportResultDto> Preview(List<ProductImportRowDto> rows);

    /// <summary>
    /// Executes the import by persisting valid rows inside a transaction.
    /// Creates categories (if they don't exist), products, and base product units.
    /// </summary>
    Result<ProductImportResultDto> Execute(List<ProductImportRowDto> rows, int userId);

    /// <summary>
    /// Generates a CSV template file with headers for product import.
    /// The template can be opened in Excel or any spreadsheet application.
    /// </summary>
    byte[] GenerateTemplate();
}
