using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Printing;
using SalesSystem.Business.Printing.Contracts;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;

namespace SalesSystem.DataAccess.Printing;

/// <summary>
/// Loads invoice data from the database and builds InvoicePrintDto via InvoicePrintDtoBuilder.
/// Encapsulates ALL database access for PrintController — controller injects only this service.
/// </summary>
public class PrintDataService : IPrintDataService
{
    private readonly IUnitOfWork _uow;
    private readonly InvoicePrintDtoBuilder _builder;
    private readonly ILogger<PrintDataService> _logger;
    private readonly ISystemSettingsRepository _systemSettingsRepo;

    public PrintDataService(
        IUnitOfWork uow,
        InvoicePrintDtoBuilder builder,
        ILogger<PrintDataService> logger,
        ISystemSettingsRepository systemSettingsRepo)
    {
        _uow = uow;
        _builder = builder;
        _logger = logger;
        _systemSettingsRepo = systemSettingsRepo;
    }

    public Result<InvoicePrintDto> GetSalesInvoicePrintData(int invoiceId)
    {
        var invoice = _uow.SalesInvoices.Query()
            .Include(i => i.Customer)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .Include(i => i.Items).ThenInclude(it => it.ProductUnit).ThenInclude(pu => pu.Unit)
            .FirstOrDefault(i => i.Id == invoiceId);

        if (invoice == null)
            return Result<InvoicePrintDto>.Failure("الفاتورة غير موجودة");

        var (storeName, storePhone, storeAddress, logoBytes, footerNote, showBalanceOnPrint, printSignature, showExpiryInInvoices, paperSize, signaturePath, printBarcode, printQRCode, printCompanyAddress) = LoadAllStoreInfo();
        var dto = _builder.BuildFromSales(invoice, storeName, storePhone, storeAddress, logoBytes);
        if (!string.IsNullOrWhiteSpace(footerNote))
            dto.FooterNote = footerNote;
        dto.ShowBalanceOnPrint = showBalanceOnPrint;
        dto.PrintSignature = printSignature;
        dto.ShowExpiryInInvoices = showExpiryInInvoices;
        dto.PaperSize = paperSize;
        dto.SignatureImagePath = string.IsNullOrWhiteSpace(signaturePath) ? null : signaturePath;
        dto.PrintBarcode = printBarcode;
        dto.PrintQRCode = printQRCode;
        dto.PrintCompanyAddress = printCompanyAddress;
        return Result<InvoicePrintDto>.Success(dto);
    }

    public Result<InvoicePrintDto> GetPurchaseInvoicePrintData(int invoiceId)
    {
        var invoice = _uow.PurchaseInvoices.Query()
            .Include(i => i.Supplier)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .Include(i => i.Items).ThenInclude(it => it.ProductUnit).ThenInclude(pu => pu.Unit)
            .FirstOrDefault(i => i.Id == invoiceId);

        if (invoice == null)
            return Result<InvoicePrintDto>.Failure("الفاتورة غير موجودة");

        var (storeName, storePhone, storeAddress, logoBytes, footerNote, showBalanceOnPrint, printSignature, showExpiryInInvoices, paperSize, signaturePath, printBarcode, printQRCode, printCompanyAddress) = LoadAllStoreInfo();
        var dto = _builder.BuildFromPurchase(invoice, storeName, storePhone, storeAddress, logoBytes);
        if (!string.IsNullOrWhiteSpace(footerNote))
            dto.FooterNote = footerNote;
        dto.ShowBalanceOnPrint = showBalanceOnPrint;
        dto.PrintSignature = printSignature;
        dto.ShowExpiryInInvoices = showExpiryInInvoices;
        dto.PaperSize = paperSize;
        dto.SignatureImagePath = string.IsNullOrWhiteSpace(signaturePath) ? null : signaturePath;
        dto.PrintBarcode = printBarcode;
        dto.PrintQRCode = printQRCode;
        dto.PrintCompanyAddress = printCompanyAddress;
        return Result<InvoicePrintDto>.Success(dto);
    }

    public Result<InvoicePrintDto> GetSalesReturnPrintData(int returnId)
    {
        var returnEntity = _uow.SalesReturns.Query()
            .Include(r => r.Customer)
            .Include(r => r.Lines)
            .FirstOrDefault(r => r.Id == returnId);

        if (returnEntity == null)
            return Result<InvoicePrintDto>.Failure("مرتجع المبيعات غير موجود");

        var (storeName, storePhone, storeAddress, logoBytes, footerNote, showBalanceOnPrint, printSignature, showExpiryInInvoices, paperSize, signaturePath, printBarcode, printQRCode, printCompanyAddress) = LoadAllStoreInfo();
        var dto = _builder.BuildFromSalesReturn(returnEntity, storeName, storePhone, storeAddress, logoBytes);
        if (!string.IsNullOrWhiteSpace(footerNote))
            dto.FooterNote = footerNote;
        dto.ShowBalanceOnPrint = showBalanceOnPrint;
        dto.PrintSignature = printSignature;
        dto.ShowExpiryInInvoices = showExpiryInInvoices;
        dto.PaperSize = paperSize;
        dto.SignatureImagePath = string.IsNullOrWhiteSpace(signaturePath) ? null : signaturePath;
        dto.PrintBarcode = printBarcode;
        dto.PrintQRCode = printQRCode;
        dto.PrintCompanyAddress = printCompanyAddress;
        return Result<InvoicePrintDto>.Success(dto);
    }

    public Result<InvoicePrintDto> GetPurchaseReturnPrintData(int returnId)
    {
        var returnEntity = _uow.PurchaseReturns.Query()
            .Include(r => r.Supplier)
            .Include(r => r.Lines)
            .FirstOrDefault(r => r.Id == returnId);

        if (returnEntity == null)
            return Result<InvoicePrintDto>.Failure("مرتجع المشتريات غير موجود");

        var (storeName, storePhone, storeAddress, logoBytes, footerNote, showBalanceOnPrint, printSignature, showExpiryInInvoices, paperSize, signaturePath, printBarcode, printQRCode, printCompanyAddress) = LoadAllStoreInfo();
        var dto = _builder.BuildFromPurchaseReturn(returnEntity, storeName, storePhone, storeAddress, logoBytes);
        if (!string.IsNullOrWhiteSpace(footerNote))
            dto.FooterNote = footerNote;
        dto.ShowBalanceOnPrint = showBalanceOnPrint;
        dto.PrintSignature = printSignature;
        dto.ShowExpiryInInvoices = showExpiryInInvoices;
        dto.PaperSize = paperSize;
        dto.SignatureImagePath = string.IsNullOrWhiteSpace(signaturePath) ? null : signaturePath;
        dto.PrintBarcode = printBarcode;
        dto.PrintQRCode = printQRCode;
        dto.PrintCompanyAddress = printCompanyAddress;
        return Result<InvoicePrintDto>.Success(dto);
    }

    /// <summary>
    /// Loads store info PLUS FooterNote from print settings.
    /// Returns 13-tuple: name, phone, address, logoBytes, footerNote,
    /// showBalanceOnPrint, printSignature, showExpiryInInvoices, paperSize, signaturePath,
    /// printBarcode, printQRCode, printCompanyAddress.
    /// </summary>
    private (string name, string phone, string address,
        byte[]? logoBytes, string? footerNote, bool showBalanceOnPrint, bool printSignature,
        bool showExpiryInInvoices, string paperSize, string? signaturePath,
        bool printBarcode, bool printQRCode, bool printCompanyAddress) LoadAllStoreInfo()
    {
        var (name, phone, address, logoBytes) = LoadStoreInfo();
        var footerNote = string.Empty;
        bool showBalanceOnPrint = true;
        bool printSignature = false;
        bool showExpiryInInvoices = false;
        string paperSize = "A4";
        string? signaturePath = null;
        bool printBarcode = false;
        bool printQRCode = false;
        bool printCompanyAddress = true;
        var sysSettingsResult = GetPrintSystemSettings();
        if (sysSettingsResult.IsSuccess && sysSettingsResult.Value != null)
        {
            footerNote = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "FooterNote")?.SettingValue ?? string.Empty;
            var showBalanceStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "ShowBalanceOnPrint")?.SettingValue ?? "true";
            var printSignatureStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "PrintSignature")?.SettingValue ?? "false";
            var showExpiryStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "ShowExpiryInInvoices")?.SettingValue ?? "false";
            var paperSizeStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "PaperSize")?.SettingValue ?? "A4";
            var printBarcodeStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "PrintBarcode")?.SettingValue ?? "false";
            var printQRCodeStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "PrintQRCode")?.SettingValue ?? "false";
            var printCompanyAddressStr = sysSettingsResult.Value
                .FirstOrDefault(s => s.SettingKey == "PrintCompanyAddress")?.SettingValue ?? "true";
            bool.TryParse(showBalanceStr, out showBalanceOnPrint);
            bool.TryParse(printSignatureStr, out printSignature);
            bool.TryParse(showExpiryStr, out showExpiryInInvoices);
            bool.TryParse(printBarcodeStr, out printBarcode);
            bool.TryParse(printQRCodeStr, out printQRCode);
            bool.TryParse(printCompanyAddressStr, out printCompanyAddress);
            paperSize = string.IsNullOrWhiteSpace(paperSizeStr) ? "A4" : paperSizeStr;
        }

        var storeSettingsResult = GetStoreSettings();
        if (storeSettingsResult.IsSuccess && storeSettingsResult.Value != null)
            signaturePath = storeSettingsResult.Value.SignaturePath;

        return (name, phone, address, logoBytes, footerNote, showBalanceOnPrint, printSignature,
            showExpiryInInvoices, paperSize, signaturePath, printBarcode, printQRCode, printCompanyAddress);
    }

    private (string name, string phone, string address,
        byte[]? logoBytes) LoadStoreInfo()
    {
        var settingsResult = GetStoreSettings();
        var sysSettingsResult = GetPrintSystemSettings();

        var settings = settingsResult.IsSuccess && settingsResult.Value != null ? settingsResult.Value : null;
        var sysSettings = sysSettingsResult.IsSuccess && sysSettingsResult.Value != null
            ? sysSettingsResult.Value
            : new List<SystemSetting>();

        var storeName = settings?.StoreName ?? "متجري";
        var storePhone = settings?.Phone ?? string.Empty;
        var storeAddress = settings?.Address ?? string.Empty;
        var logoPath = sysSettings
            .FirstOrDefault(s => s.SettingKey == "LogoPath")?.SettingValue;

        byte[]? logoBytes = null;
        if (!string.IsNullOrWhiteSpace(logoPath) && File.Exists(logoPath))
        {
            try { logoBytes = File.ReadAllBytes(logoPath); }
            catch { _logger.LogWarning("Could not load logo from {Path}", logoPath); }
        }

        var showLogo = _systemSettingsRepo.GetBool("ShowLogo", true);
        if (!showLogo)
        {
            logoBytes = null;
            _logger.LogDebug("Logo hidden via ShowLogo setting");
        }

        return (storeName, storePhone, storeAddress, logoBytes);
    }

    public Result<StoreSettingsDto> GetStoreSettings()
    {
        try
        {
            var storeName = _systemSettingsRepo.GetString("Store.Name", "متجري");
            var phone = _systemSettingsRepo.GetString("Store.Phone", "");
            var address = _systemSettingsRepo.GetString("Store.Address", "");
            var logoPath = _systemSettingsRepo.GetString("Store.LogoPath", "");
            var email = _systemSettingsRepo.GetString("Store.Email", "");
            _ = bool.TryParse(_systemSettingsRepo.GetString("Store.EnableStockAlerts", "false"), out var enableStockAlerts);
            _ = bool.TryParse(_systemSettingsRepo.GetString("Store.AllowNegativeStock", "false"), out var allowNegativeStock);
            var signaturePath = _systemSettingsRepo.GetString("Store.SignaturePath", "");

            var dto = new StoreSettingsDto(
                1,
                storeName ?? "متجري",
                phone,
                address,
                logoPath,
                email,
                enableStockAlerts,
                allowNegativeStock,
                "",         // DEPRECATED: InvoicePrefix
                null, null, 30, null,
                signaturePath);

            return Result<StoreSettingsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading store settings");
            return Result<StoreSettingsDto>.Failure("فشل في تحميل إعدادات المتجر");
        }
    }

    public Result<List<SystemSetting>> GetPrintSystemSettings()
    {
        try
        {
            var settings = _uow.SystemSettings.Query()
                .Where(s => s.Category == "Print")
                .ToList();
            return Result<List<SystemSetting>>.Success(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading print system settings");
            return Result<List<SystemSetting>>.Failure("فشل في تحميل إعدادات الطباعة");
        }
    }

    // ─── Print Settings Management ────────────────────────────────────────

    public Result<PrintSettingsDto> GetPrintSettings()
    {
        try
        {
            var sysSettingsResult = GetPrintSystemSettings();
            var sysSettings = sysSettingsResult.IsSuccess && sysSettingsResult.Value != null
                ? sysSettingsResult.Value
                : new List<SystemSetting>();

            var thermalPrinterName = GetSettingValue(sysSettings, "ThermalPrinterName", "");
            var a4PrinterName = GetSettingValue(sysSettings, "A4PrinterName", "");
            var logoPath = GetSettingValue(sysSettings, "LogoPath", "");
            var autoPrintStr = GetSettingValue(sysSettings, "AutoPrintOnPost", "false");
            var receiptHeader = GetSettingValue(sysSettings, "ReceiptHeader", "");
            var receiptFooter = GetSettingValue(sysSettings, "ReceiptFooter", "");
            var escPosCodePageStr = GetSettingValue(sysSettings, "EscPosCodePage", "22");

            var paperSize = GetSettingValue(sysSettings, "PaperSize", "A4");
            var printCopiesStr = GetSettingValue(sysSettings, "PrintCopies", "1");
            var showBalanceStr = GetSettingValue(sysSettings, "ShowBalanceOnPrint", "true");
            var printSignatureStr = GetSettingValue(sysSettings, "PrintSignature", "false");
            var showLogoStr = GetSettingValue(sysSettings, "ShowLogo", "true");
            var footerNote = GetSettingValue(sysSettings, "FooterNote", "");
            var printBarcodeStr = GetSettingValue(sysSettings, "PrintBarcode", "false");
            var printQRCodeStr = GetSettingValue(sysSettings, "PrintQRCode", "false");
            var printCompanyAddressStr = GetSettingValue(sysSettings, "PrintCompanyAddress", "true");

            bool.TryParse(autoPrintStr, out var autoPrintOnPost);
            int.TryParse(escPosCodePageStr, out var escPosCodePage);
            int.TryParse(printCopiesStr, out var printCopies);
            bool.TryParse(showBalanceStr, out var showBalanceOnPrint);
            bool.TryParse(printSignatureStr, out var printSignature);
            bool.TryParse(showLogoStr, out var showLogo);
            bool.TryParse(printBarcodeStr, out var printBarcode);
            bool.TryParse(printQRCodeStr, out var printQRCode);
            bool.TryParse(printCompanyAddressStr, out var printCompanyAddress);

            var dto = new PrintSettingsDto(
                thermalPrinterName,
                a4PrinterName,
                logoPath,
                autoPrintOnPost,
                receiptHeader,
                receiptFooter,
                escPosCodePage,
                paperSize,
                printCopies,
                showBalanceOnPrint,
                printSignature,
                showLogo,
                footerNote,
                printBarcode,
                printQRCode,
                printCompanyAddress);

            return Result<PrintSettingsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading print settings");
            return Result<PrintSettingsDto>.Failure("فشل في تحميل إعدادات الطباعة");
        }
    }

    public Result UpdatePrintSettings(UpdatePrintSettingsRequest request)
    {
        try
        {
            _systemSettingsRepo.SetString("ThermalPrinterName", request.ThermalPrinterName ?? "");
            _systemSettingsRepo.SetString("A4PrinterName", request.A4PrinterName ?? "");
            _systemSettingsRepo.SetString("LogoPath", request.LogoPath ?? "");
            _systemSettingsRepo.SetString("AutoPrintOnPost", request.AutoPrintOnPost.ToString().ToLower());
            _systemSettingsRepo.SetString("ReceiptHeader", request.ReceiptHeader ?? "");
            _systemSettingsRepo.SetString("ReceiptFooter", request.ReceiptFooter ?? "");
            _systemSettingsRepo.SetString("EscPosCodePage", request.EscPosCodePage.ToString());
            _systemSettingsRepo.SetString("PaperSize", request.PaperSize ?? "A4");
            _systemSettingsRepo.SetString("PrintCopies", request.PrintCopies.ToString());
            _systemSettingsRepo.SetString("ShowBalanceOnPrint", request.ShowBalanceOnPrint.ToString().ToLower());
            _systemSettingsRepo.SetString("PrintSignature", request.PrintSignature.ToString().ToLower());
            _systemSettingsRepo.SetString("ShowLogo", request.ShowLogo.ToString().ToLower());
            _systemSettingsRepo.SetString("FooterNote", request.FooterNote ?? "");
            _systemSettingsRepo.SetString("PrintBarcode", request.PrintBarcode.ToString().ToLower());
            _systemSettingsRepo.SetString("PrintQRCode", request.PrintQRCode.ToString().ToLower());
            _systemSettingsRepo.SetString("PrintCompanyAddress", request.PrintCompanyAddress.ToString().ToLower());

            _uow.SaveChanges();
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating print settings");
            return Result.Failure("فشل في حفظ إعدادات الطباعة");
        }
    }

    private static string GetSettingValue(List<SystemSetting> settings, string key, string defaultValue)
    {
        return settings.FirstOrDefault(s =>
            s.SettingKey.Equals(key, StringComparison.OrdinalIgnoreCase))?.SettingValue ?? defaultValue;
    }
}
