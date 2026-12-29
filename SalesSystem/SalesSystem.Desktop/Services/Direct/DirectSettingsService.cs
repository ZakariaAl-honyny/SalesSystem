using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة إعدادات المتجر — ينادي طبقة الأعمال داخل نفس العملية.
/// </summary>
public class DirectSettingsService : ISettingsDesktopService
{
    private readonly BizInterfaces.IStoreSettingsService _storeSettings;
    private readonly ISessionService _session;

    public DirectSettingsService(BizInterfaces.IStoreSettingsService storeSettings, ISessionService session)
    {
        _storeSettings = storeSettings;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<dynamic> GetSettings()
    {
        try
        {
            var result = _storeSettings.GetSettings();
            return result.IsSuccess
                ? Result<dynamic>.Success(result.Value!)
                : Result<dynamic>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception)
        {
            return Result<dynamic>.Failure("تعذر تحميل إعدادات المتجر. حاول مرة أخرى.");
        }
    }

    public Result UpdateSettings(object settings)
    {
        try
        {
            var request = ToUpdateRequest(settings);
            if (request is null)
                return Result.Failure("بيانات الإعدادات غير صالحة.");

            return _storeSettings.UpdateSettings(request, UserId);
        }
        catch (Exception)
        {
            return Result.Failure("تعذر تحديث إعدادات المتجر. حاول مرة أخرى.");
        }
    }

    public Result<Dictionary<string, string>> GetAllSystemSettings()
    {
        try
        {
            return _storeSettings.GetAllSystemSettings();
        }
        catch (Exception)
        {
            return Result<Dictionary<string, string>>.Failure("تعذر تحميل إعدادات النظام. حاول مرة أخرى.");
        }
    }

    public Result UpdateSystemSettings(Dictionary<string, string> settings)
    {
        try
        {
            return _storeSettings.UpdateSystemSettings(settings);
        }
        catch (Exception)
        {
            return Result.Failure("تعذر تحديث إعدادات النظام. حاول مرة أخرى.");
        }
    }

    public void RefreshCache()
    {
        // TODO: تحديث ذاكرة الواجهة المؤقتة بعد تغيير الإعدادات — لا يوجد مقابل في طبقة الأعمال
        // (خدمة الأعمال تقرأ الإعدادات من قاعدة البيانات مباشرة، فلا حاجة لعملية إضافية هنا).
    }

    // ─── Mapping: object → UpdateSettingsRequest ──────────────────────────

    private static UpdateSettingsRequest? ToUpdateRequest(object? settings) => settings switch
    {
        null => null,
        UpdateSettingsRequest request => request,
        StoreSettingsDto dto => new UpdateSettingsRequest(
            StoreName: dto.StoreName,
            Address: dto.Address,
            Phone: dto.Phone,
            Email: dto.Email,
            LogoUrl: dto.LogoPath,
            EnableStockAlerts: dto.EnableStockAlerts,
            AllowNegativeStock: dto.AllowNegativeStock,
            InvoicePrefix: dto.InvoicePrefix,
            BackupPath: dto.BackupPath,
            BackupScheduleTime: dto.BackupScheduleTime,
            BackupRetentionDays: dto.BackupRetentionDays,
            UpdateServerUrl: dto.UpdateServerUrl,
            SignatureUrl: dto.SignaturePath),
        _ => null
    };
}
