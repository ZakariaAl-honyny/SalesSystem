using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

/// <summary>
/// Manages store-level settings and system-wide configuration.
/// All settings are now stored in the <see cref="SystemSetting"/> key-value table.
/// </summary>
public sealed class StoreSettingsService : IStoreSettingsService
{
    private readonly IUnitOfWork _uow;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly ILogger<StoreSettingsService> _logger;

    // SystemSetting key prefixes
    private const string Prefix = "Store.";
    private const string KeyStoreName = Prefix + "Name";
    private const string KeyPhone = Prefix + "Phone";
    private const string KeyAddress = Prefix + "Address";
    private const string KeyLogoPath = Prefix + "LogoPath";
    private const string KeyEmail = Prefix + "Email";
    private const string KeyEnableStockAlerts = Prefix + "EnableStockAlerts";
    private const string KeyAllowNegativeStock = Prefix + "AllowNegativeStock";
    private const string KeySignaturePath = Prefix + "SignaturePath";

    public StoreSettingsService(IUnitOfWork uow, ISystemSettingsRepository systemSettingsRepo, ILogger<StoreSettingsService> logger)
    {
        _uow = uow;
        _systemSettingsRepo = systemSettingsRepo;
        _logger = logger;
    }

    public Result<StoreSettingsDto> GetSettings()
    {
        try
        {
            var dto = LoadSettingsFromSystem();
            return Result<StoreSettingsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading store settings");
            return Result<StoreSettingsDto>.Failure("فشل في تحميل إعدادات المتجر");
        }
    }

    public Result<StoreSettingsDto> UpdateSettings(UpdateSettingsRequest request, int userId)
    {
        try
        {
            _uow.ExecuteTransaction(() =>
            {
                // Persist individual SystemSetting key-value pairs
                _systemSettingsRepo.SetString(KeyStoreName, request.StoreName ?? "متجر المبيعات", category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyPhone, request.Phone ?? "", category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyAddress, request.Address ?? "", category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyLogoPath, request.LogoUrl ?? "", category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyEmail, request.Email ?? "", category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyEnableStockAlerts, request.EnableStockAlerts.ToString().ToLower(), category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeyAllowNegativeStock, request.AllowNegativeStock.ToString().ToLower(), category: "Store", userId: userId);
                _systemSettingsRepo.SetString(KeySignaturePath, request.SignatureUrl ?? "", category: "Store", userId: userId);

                _systemSettingsRepo.SetString("Backup.BackupPath", request.BackupPath ?? "", userId: userId);
                _systemSettingsRepo.SetString("Backup.ScheduleTime", request.BackupScheduleTime ?? "02:00", userId: userId);
                _systemSettingsRepo.SetString("Backup.RetentionDays", request.BackupRetentionDays.ToString(), userId: userId);
                _systemSettingsRepo.SetString("Update.ServerUrl", request.UpdateServerUrl ?? "", userId: userId);

                _uow.SaveChanges();
            });

            _logger.LogInformation("Store settings updated by user {UserId}", userId);

            var dto = LoadSettingsFromSystem();
            return Result<StoreSettingsDto>.Success(dto);
        }
        catch (DomainException ex)
        {
            return Result<StoreSettingsDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving store settings");
            return Result<StoreSettingsDto>.Failure("حدث خطأ أثناء حفظ الإعدادات");
        }
    }

    public Result<Dictionary<string, string>> GetAllSystemSettings()
    {
        try
        {
            var settings = _systemSettingsRepo.GetAllSystemSettings();
            return Result<Dictionary<string, string>>.Success(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading system settings");
            return Result<Dictionary<string, string>>.Failure("فشل في تحميل إعدادات النظام");
        }
    }

    public Result UpdateSystemSettings(Dictionary<string, string> settings)
    {
        try
        {
            var validationError = ValidateSystemSettings(settings);
            if (validationError != null)
                return Result.Failure(validationError);

            _systemSettingsRepo.SetBatchSystemSettings(settings);
            _uow.SaveChanges();
            _logger.LogInformation("System settings updated in batch ({Count} keys)", settings.Count);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving system settings");
            return Result.Failure("فشل في حفظ إعدادات النظام");
        }
    }

    private StoreSettingsDto LoadSettingsFromSystem()
    {
        var backupPath = _systemSettingsRepo.GetString("Backup.BackupPath", "");
        var scheduleTime = _systemSettingsRepo.GetString("Backup.ScheduleTime", "02:00");
        var retentionStr = _systemSettingsRepo.GetString("Backup.RetentionDays", "30");
        _ = int.TryParse(retentionStr, out var retentionDays);
        var updateServerUrl = _systemSettingsRepo.GetString("Update.ServerUrl", "");

        var storeName = _systemSettingsRepo.GetString(KeyStoreName, "متجر المبيعات");
        var phone = _systemSettingsRepo.GetString(KeyPhone, "");
        var address = _systemSettingsRepo.GetString(KeyAddress, "");
        var logoPath = _systemSettingsRepo.GetString(KeyLogoPath, "");
        var email = _systemSettingsRepo.GetString(KeyEmail, "");
        var signaturePath = _systemSettingsRepo.GetString(KeySignaturePath, "");

        _ = bool.TryParse(_systemSettingsRepo.GetString(KeyEnableStockAlerts, "false"), out var enableStockAlerts);
        _ = bool.TryParse(_systemSettingsRepo.GetString(KeyAllowNegativeStock, "false"), out var allowNegativeStock);

        return new StoreSettingsDto(
            1,                          // Virtual Id
            storeName ?? "",
            phone,
            address,
            logoPath,
            email,
            enableStockAlerts,
            allowNegativeStock,
            "",                         // DEPRECATED: InvoicePrefix — use InvoiceNo (int) instead
            backupPath,
            scheduleTime,
            retentionDays,
            updateServerUrl,
            signaturePath);
    }

    private static string? ValidateSystemSettings(Dictionary<string, string> settings)
    {
        foreach (var kvp in settings)
        {
            if (string.IsNullOrWhiteSpace(kvp.Key))
                return "مفتاح الإعداد لا يمكن أن يكون فارغاً";

            var value = kvp.Value;
            switch (kvp.Key)
            {
                // Integer-only settings
                case "StockAlertDays":
                case "DefaultCashCustomerId":
                case "DefaultCashSupplierId":
                case "ExpiryAlertDays":
                    if (!int.TryParse(value, out var intVal) || intVal < 0)
                        return $"قيمة '{kvp.Key}' يجب أن تكون رقماً صحيحاً موجباً";
                    if (kvp.Key == "StockAlertDays" && (intVal < 1 || intVal > 365))
                        return "أيام تنبيه المخزون يجب أن تكون بين 1 و 365";
                    break;

                case "PrintCopies":
                    if (!int.TryParse(value, out var copiesVal))
                        return $"قيمة '{kvp.Key}' يجب أن تكون رقماً صحيحاً";
                    if (copiesVal < 1 || copiesVal > 10)
                        return $"قيمة '{kvp.Key}' يجب أن تكون بين 1 و 10";
                    break;

                // Boolean-only settings
                case "AllowNegativeStock":
                case "AutoPostInvoices":
                case "AllowDrafts":
                case "ShowProfitInInvoice":
                case "PreventBelowRetailPrice":
                case "AllowBelowCostSale":
                case "ShowExpiryInInvoices":
                case "PurchaseAutoPost":
                case "AutoGenerateBarcode":
                case "ShowLogo":
                case "LowStockAlert":
                case "ExpiryAlert":
                case "CreditLimitAlert":
                case "ShowBalanceOnPrint":
                case "PrintSignature":
                case "AutoPrintAfterPosting":
                case "AllowNegativeCash":
                case "AllowDuplicateBarcode":
                case "EnableAttachments":
                case "EnableNotifications":
                case "RequireBatchOnPurchase":
                case "RequireExpiryOnPurchase":
                case "PrintBarcode":
                case "PrintQRCode":
                case "PrintCompanyAddress":
                    if (!bool.TryParse(value, out _))
                        return $"قيمة '{kvp.Key}' يجب أن تكون true أو false";
                    break;

                case "DefaultWarehouse":
                    if (!int.TryParse(value, out var warehouseVal) || warehouseVal < 1)
                        return "المستودع الافتراضي يجب أن يكون رقماً موجباً أكبر من 0";
                    break;

                case "DefaultCashBox":
                    if (!int.TryParse(value, out var cashBoxVal) || cashBoxVal < 1)
                        return "الصندوق الافتراضي يجب أن يكون رقماً موجباً أكبر من 0";
                    break;

                case "PaperSize":
                    if (value != "A4" && value != "Letter" && value != "Thermal")
                        return $"قيمة '{kvp.Key}' يجب أن تكون A4 أو Letter أو Thermal";
                    break;
            }
        }
        return null;
    }
}
