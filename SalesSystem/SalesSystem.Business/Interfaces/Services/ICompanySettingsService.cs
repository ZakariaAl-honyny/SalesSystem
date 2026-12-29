using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for managing company-wide settings (name, contact, logo).
/// CompanySettings is a singleton row (Id = 1) enforced at the database level.
/// </summary>
public interface ICompanySettingsService
{
    /// <summary>
    /// Gets the current company settings.
    /// </summary>
    Result<CompanySettingsDto> Get();

    /// <summary>
    /// Updates the company settings.
    /// </summary>
    Result<CompanySettingsDto> Update(UpdateCompanySettingsRequest request, int? userId = null);
}
