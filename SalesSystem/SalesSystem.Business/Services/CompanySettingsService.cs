using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

/// <summary>
/// Service for managing company-wide settings.
/// CompanySettings is a singleton row (Id = 1) enforced at the database level.
/// </summary>
public class CompanySettingsService : ICompanySettingsService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CompanySettingsService> _logger;

    public CompanySettingsService(IUnitOfWork uow, ILogger<CompanySettingsService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<CompanySettingsDto> Get()
    {
        try
        {
            var settings = _uow.CompanySettings.FirstOrDefault(s => s.Id == 1);
            if (settings == null)
                return Result<CompanySettingsDto>.Failure("إعدادات الشركة غير موجودة", ErrorCodes.NotFound);

            return Result<CompanySettingsDto>.Success(MapToDto(settings));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving company settings");
            return Result<CompanySettingsDto>.Failure("حدث خطأ أثناء استرجاع إعدادات الشركة");
        }
    }

    public Result<CompanySettingsDto> Update(UpdateCompanySettingsRequest request, int? userId = null)
    {
        try
        {
            var settings = _uow.CompanySettings.FirstOrDefault(s => s.Id == 1);
            if (settings == null)
                return Result<CompanySettingsDto>.Failure("إعدادات الشركة غير موجودة", ErrorCodes.NotFound);

            settings.Update(
                request.CompanyName,
                request.Phone,
                request.Email,
                request.Address,
                request.LogoPath);

            _uow.SaveChanges();

            _logger.LogInformation("Company settings updated by user {UserId}", userId);

            return Result<CompanySettingsDto>.Success(MapToDto(settings));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating company settings: {Message}", ex.Message);
            return Result<CompanySettingsDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company settings");
            return Result<CompanySettingsDto>.Failure("حدث خطأ أثناء تحديث إعدادات الشركة");
        }
    }

    private static CompanySettingsDto MapToDto(CompanySettings settings)
    {
        return new CompanySettingsDto(
            settings.Id,
            settings.CompanyName,
            settings.Phone,
            settings.Email,
            settings.Address,
            settings.LogoPath
        );
    }
}
