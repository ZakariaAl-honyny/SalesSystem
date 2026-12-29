using System.Collections.Generic;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Printing.Contracts;

/// <summary>
/// Service interface for loading invoice data for printing.
/// Replaces direct SalesDbContext access from PrintController.
/// </summary>
public interface IPrintDataService
{
    /// <summary>
    /// Gets sales invoice print data including store info, or null if not found.
    /// </summary>
    Result<InvoicePrintDto> GetSalesInvoicePrintData(int invoiceId);

    /// <summary>
    /// Gets purchase invoice print data including store info, or null if not found.
    /// </summary>
    Result<InvoicePrintDto> GetPurchaseInvoicePrintData(int invoiceId);

    /// <summary>
    /// Gets sales return print data including store info.
    /// </summary>
    Result<InvoicePrintDto> GetSalesReturnPrintData(int returnId);

    /// <summary>
    /// Gets purchase return print data including store info.
    /// </summary>
    Result<InvoicePrintDto> GetPurchaseReturnPrintData(int returnId);

    /// <summary>
    /// Gets the store settings for print header info.
    /// </summary>
    Result<StoreSettingsDto> GetStoreSettings();

    /// <summary>
    /// Gets all print settings as a PrintSettingsDto.
    /// Reads from SystemSettings (Category="Print").
    /// </summary>
    Result<PrintSettingsDto> GetPrintSettings();

    /// <summary>
    /// Updates all print settings via upsert into SystemSettings (Category="Print").
    /// </summary>
    Result UpdatePrintSettings(UpdatePrintSettingsRequest request);
}
