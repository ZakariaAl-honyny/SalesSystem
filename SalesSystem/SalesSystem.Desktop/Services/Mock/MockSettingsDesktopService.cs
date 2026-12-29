using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة الإعدادات — تعيد إعدادات افتراضية صالحة.
/// إعدادات <c>SystemSettings</c> تُحفظ في قاموس ذاكرة واحد للجلسة (بلا قاعدة بيانات)
/// فتُقرأ وتُحدَّث معاً — ومنها <c>DefaultWarehouse</c> و<c>DefaultCashBox</c>
/// و<c>DefaultCashCustomerId</c> و<c>DefaultCashSupplierId</c>.
/// </summary>
public class MockSettingsDesktopService : ISettingsDesktopService
{
    // المخزن الواحد في الذاكرة لكل استدعاءات الخدمة — لا نسخة تُسلَّم للمستدعي بل نسخة منه.
    private static readonly Dictionary<string, string> SystemSettings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["StoreName"] = "محل التجريبي",
        ["Phone"] = "01-234567",
        ["Address"] = "شارع الستين - صنعاء",
        ["EnableStockAlerts"] = "true",
        ["AllowNegativeStock"] = "false",
        ["InvoicePrefix"] = "INV",
        ["DefaultWarehouse"] = "1",
        ["DefaultCashBox"] = "1",
        ["DefaultCashCustomerId"] = "1",
        ["DefaultCashSupplierId"] = "1"
    };

    public Result<dynamic> GetSettings()
    {
        dynamic settings = new System.Dynamic.ExpandoObject();
        settings.storeName = "محل التجريبي";
        settings.phone = "01-234567";
        settings.address = "شارع الستين - صنعاء";
        settings.logoPath = (string?)null;
        settings.email = (string?)null;
        settings.enableStockAlerts = true;
        settings.allowNegativeStock = false;
        settings.invoicePrefix = "INV";
        settings.backupPath = (string?)null;
        settings.backupScheduleTime = "02:00";
        settings.backupRetentionDays = 30;
        settings.updateServerUrl = (string?)null;
        settings.signaturePath = (string?)null;

        return Result<dynamic>.Success(settings);
    }

    public Result UpdateSettings(object settings)
    {
        return Result.Success();
    }

    public Result<Dictionary<string, string>> GetAllSystemSettings()
    {
        // نسخة منفصلة حتى لا يعدّل المستدعي المخزن المشترك.
        var dict = new Dictionary<string, string>(SystemSettings, StringComparer.OrdinalIgnoreCase);
        return Result<Dictionary<string, string>>.Success(dict);
    }

    public Result UpdateSystemSettings(Dictionary<string, string> settings)
    {
        if (settings is not null)
        {
            // تكافؤ رفض المفاتيح الرقمية الموجبة مع StoreSettingsService.ValidateSystemSettings (RULE-N167).
            foreach (var kvp in settings)
            {
                if (string.Equals(kvp.Key, "DefaultWarehouse", StringComparison.OrdinalIgnoreCase)
                    && (!int.TryParse(kvp.Value, out var warehouseVal) || warehouseVal < 1))
                {
                    return Result.Failure(
                        "المستودع الافتراضي يجب أن يكون رقماً موجباً أكبر من 0");
                }

                if (string.Equals(kvp.Key, "DefaultCashBox", StringComparison.OrdinalIgnoreCase)
                    && (!int.TryParse(kvp.Value, out var cashBoxVal) || cashBoxVal < 1))
                {
                    return Result.Failure(
                        "الصندوق الافتراضي يجب أن يكون رقماً موجباً أكبر من 0");
                }

                // نظير StoreSettingsService.ValidateSystemSettings:175-182 — يقبل ≥ 0.
                if (string.Equals(kvp.Key, "DefaultCashCustomerId", StringComparison.OrdinalIgnoreCase)
                    && (!int.TryParse(kvp.Value, out var cashCustomerVal) || cashCustomerVal < 0))
                {
                    return Result.Failure(
                        $"قيمة '{kvp.Key}' يجب أن تكون رقماً صحيحاً موجباً");
                }

                if (string.Equals(kvp.Key, "DefaultCashSupplierId", StringComparison.OrdinalIgnoreCase)
                    && (!int.TryParse(kvp.Value, out var cashSupplierVal) || cashSupplierVal < 0))
                {
                    return Result.Failure(
                        $"قيمة '{kvp.Key}' يجب أن تكون رقماً صحيحاً موجباً");
                }
            }

            foreach (var kvp in settings)
                SystemSettings[kvp.Key] = kvp.Value;
        }

        return Result.Success();
    }

    public void RefreshCache()
    {
        // محاكاة — لا حاجة لفعل شيء
    }
}
