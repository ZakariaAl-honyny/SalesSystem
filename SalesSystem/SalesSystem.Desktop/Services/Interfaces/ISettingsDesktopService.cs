using SalesSystem.Common;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISettingsDesktopService
{
    Result<dynamic> GetSettings();
    Result UpdateSettings(object settings);
    Result<Dictionary<string, string>> GetAllSystemSettings();
    Result UpdateSystemSettings(Dictionary<string, string> settings);
    void RefreshCache();
}
