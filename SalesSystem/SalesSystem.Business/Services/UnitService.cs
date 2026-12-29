using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;
namespace SalesSystem.Business.Services;

public class UnitService : IUnitService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<UnitService> _logger;

    public UnitService(IUnitOfWork uow, ILogger<UnitService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<UnitDto> GetById(int id)
    {
        var unit = _uow.Units.FirstOrDefaultIgnoreFilters(u => u.Id == id);
        if (unit == null)
            return Result<UnitDto>.Failure("الوحدة غير موجودة", ErrorCodes.NotFound);

        return Result<UnitDto>.Success(MapToDto(unit));
    }

    public Result<PagedResult<UnitDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false)
    {
        System.Linq.Expressions.Expression<System.Func<Unit, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = u => u.Name.Contains(s) || (u.Symbol != null && u.Symbol.Contains(s));
        }

        var (items, total) = _uow.Units.GetPaged(
            predicate, q => q.OrderBy(u => u.Name), page, pageSize, includeInactive);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<UnitDto>>.Success(PagedResult<UnitDto>.Create(dtos, total, page, pageSize));
    }

    public Result<UnitDto> Create(CreateUnitRequest request)
    {
        try
        {
            if (_uow.Units.Any(u => u.Name == request.Name))
                return Result<UnitDto>.Failure("اسم الوحدة مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            // Unit.Create expects (name, nameEn?, symbol?, isSystem)
            var unit = Unit.Create(name: request.Name, symbol: request.Symbol);

            _uow.Units.Add(unit);
            _uow.SaveChanges();

            _logger.LogInformation("Unit created: {UnitName} (ID: {UnitId})", unit.Name, unit.Id);

            return Result<UnitDto>.Success(MapToDto(unit));
        }
        catch (DomainException ex)
        {
            return Result<UnitDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating unit");
            return Result<UnitDto>.Failure("حدث خطأ أثناء إضافة الوحدة.");
        }
    }

    public Result<UnitDto> Update(int id, UpdateUnitRequest request)
    {
        try
        {
            var unit = _uow.Units.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (unit == null)
                return Result<UnitDto>.Failure("الوحدة غير موجودة", ErrorCodes.NotFound);

            if (_uow.Units.Any(u => u.Name == request.Name && u.Id != id))
                return Result<UnitDto>.Failure("اسم الوحدة مستخدم بالفعل", ErrorCodes.DuplicateEntry);

            if (!request.IsActive && unit.IsActive &&
                _uow.ProductUnits.Any(pu => pu.UnitId == id))
                return Result<UnitDto>.Failure("لا يمكن تعطيل الوحدة لأنها مرتبطة بمنتجات");

            // Unit.Update expects (name, nameEn?, symbol?)
            unit.Update(name: request.Name, symbol: request.Symbol);

            if (request.IsActive && !unit.IsActive) unit.Restore();
            else if (!request.IsActive && unit.IsActive) unit.MarkAsDeleted();

            _uow.Units.Update(unit);
            _uow.SaveChanges();

            _logger.LogInformation("Unit updated: {UnitName} (ID: {UnitId})", unit.Name, unit.Id);

            return Result<UnitDto>.Success(MapToDto(unit));
        }
        catch (DomainException ex)
        {
            return Result<UnitDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating unit {Id}", id);
            return Result<UnitDto>.Failure("حدث خطأ أثناء تحديث بيانات الوحدة.");
        }
    }

    public Result Delete(int id)
    {
        try
        {
            var unit = _uow.Units.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (unit == null)
                return Result.Failure("الوحدة غير موجودة", ErrorCodes.NotFound);

            if (_uow.ProductUnits.Any(pu => pu.UnitId == id))
                return Result.Failure("لا يمكن حذف الوحدة لأنها مرتبطة بمنتجات");

            _uow.Units.SoftDelete(id);
            _uow.SaveChanges();

            _logger.LogInformation("Unit soft-deleted: {UnitId}", id);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation deleting unit {UnitId}", id);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting unit {Id}", id);
            return Result.Failure("حدث خطأ أثناء حذف الوحدة.");
        }
    }

    public Result PermanentDelete(int id)
    {
        var unit = _uow.Units.FirstOrDefaultIgnoreFilters(u => u.Id == id);
        if (unit == null)
            return Result.Failure("الوحدة غير موجودة", ErrorCodes.NotFound);

        if (_uow.ProductUnits.Any(pu => pu.UnitId == id))
            return Result.Failure("لا يمكن حذف الوحدة نهائياً لأنها مرتبطة بمنتجات");

        try
        {
            _uow.Units.HardDelete(id);
            _uow.SaveChanges();

            _logger.LogInformation("Unit permanently deleted: {UnitId}", id);
            return Result.Success();
        }
        catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdate") || ex.GetType().Name.Contains("Sql"))
        {
            _logger.LogError(ex, "Failed to permanently delete unit {UnitId} due to database constraint", id);
            return Result.Failure("لا يمكن حذف الوحدة نهائياً. قد تكون مرتبطة ببيانات أخرى في النظام.");
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            var unit = _uow.Units.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (unit == null)
                return Result.Failure("الوحدة غير موجودة", ErrorCodes.NotFound);

            unit.Restore();
            _uow.SaveChanges();

            _logger.LogInformation("Unit reactivated: {Name} (ID: {Id})", unit.Name, id);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation reactivating unit {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating unit {Id}", id);
            return Result.Failure("حدث خطأ أثناء إعادة تنشيط الوحدة");
        }
    }

    private static UnitDto MapToDto(Unit u)
    {
        return new UnitDto(u.Id, u.Name, u.Symbol, u.IsActive, u.CreatedByUserName, u.UpdatedByUserName);
    }
}
