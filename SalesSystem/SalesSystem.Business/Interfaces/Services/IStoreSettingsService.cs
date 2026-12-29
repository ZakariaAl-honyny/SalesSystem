using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface IStoreSettingsService
{
    Result<StoreSettingsDto> GetSettings();
    Result<StoreSettingsDto> UpdateSettings(UpdateSettingsRequest request, int userId);

    /// <summary>
    /// Returns ALL system settings as a flat key-value dictionary.
    /// </summary>
    Result<Dictionary<string, string>> GetAllSystemSettings();

    /// <summary>
    /// Batch-updates multiple system settings and persists changes.
    /// </summary>
    Result UpdateSystemSettings(Dictionary<string, string> settings);
}
