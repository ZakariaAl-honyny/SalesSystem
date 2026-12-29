using SalesSystem.Business.Printing.Contracts;
using SalesSystem.DTO.Common;

namespace SalesSystem.Business.Printing;

public interface IPrintService
{
    /// <summary>
    /// Generates PDF preview and opens WPF preview window.
    /// </summary>
    PrintResult PreviewA4(InvoicePrintDto invoice);

    /// <summary>
    /// Generates PDF and sends directly to configured A4 printer.
    /// </summary>
    PrintResult PrintA4(InvoicePrintDto invoice);

    /// <summary>
    /// Sends condensed receipt to configured 80mm thermal printer via ESC/POS.
    /// </summary>
    PrintResult PrintThermal(InvoicePrintDto invoice);

    /// <summary>
    /// Saves PDF to user-chosen file path.
    /// </summary>
    PrintResult SavePdf(InvoicePrintDto invoice, string filePath);

    /// <summary>
    /// Generates raw A4 PDF bytes for the given invoice data.
    /// Returns Result with byte array for direct download or further processing.
    /// </summary>
    Result<byte[]> GenerateA4PdfBytes(InvoicePrintDto invoice);
}

/// <summary>
/// Result object — never throw exceptions to the caller.
/// </summary>
public record PrintResult
{
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    public string? OutputFilePath { get; init; }

    public static PrintResult Success(string? filePath = null)
        => new() { IsSuccess = true, OutputFilePath = filePath };

    public static PrintResult Failure(string errorMessage)
        => new() { IsSuccess = false, ErrorMessage = errorMessage };
}
