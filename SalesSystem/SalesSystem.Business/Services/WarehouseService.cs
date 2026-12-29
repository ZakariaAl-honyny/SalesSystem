using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;


namespace SalesSystem.Business.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<WarehouseService> _logger;

    private const string DefaultWarehouseKey = "DefaultWarehouse";

    public WarehouseService(IUnitOfWork uow, ILogger<WarehouseService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result<WarehouseDto> GetById(int id)
    {
        var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
        if (warehouse == null)
            return Result<WarehouseDto>.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public Result<PagedResult<WarehouseDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false)
    {
        System.Linq.Expressions.Expression<System.Func<Warehouse, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = w => w.Name.Contains(s);
        }

        var (items, total) = _uow.Warehouses.GetPaged(
            predicate, q => q.OrderBy(w => w.Name), page, pageSize, includeInactive);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<WarehouseDto>>.Success(PagedResult<WarehouseDto>.Create(dtos, total, page, pageSize));
    }

    public Result<WarehouseDto> Create(CreateWarehouseRequest request)
    {
        if (_uow.Warehouses.Any(w => w.Name == request.Name))
            return Result<WarehouseDto>.Failure("اسم المخزن مستخدم بالفعل", ErrorCodes.DuplicateEntry);

        var warehouse = Warehouse.Create(
            request.Name,
            request.Phone,
            request.Address,
            request.Notes
        );

        _uow.Warehouses.Add(warehouse);
        _uow.SaveChanges();

        _logger.LogInformation("Warehouse created: {Name} (ID: {Id})", warehouse.Name, warehouse.Id);
        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public Result<WarehouseDto> Update(int id, UpdateWarehouseRequest request)
    {
        var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
        if (warehouse == null)
            return Result<WarehouseDto>.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (_uow.Warehouses.Any(w => w.Name == request.Name && w.Id != id))
            return Result<WarehouseDto>.Failure("اسم المخزن مستخدم بالفعل", ErrorCodes.DuplicateEntry);

        if (!request.IsActive && warehouse.IsActive)
        {
            if (_uow.WarehouseStocks.Any(ws => ws.WarehouseId == id))
                return Result<WarehouseDto>.Failure("لا يمكن تعطيل المخزن لوجود مخزون مسجل عليه");

            var defaultSetting = _uow.SystemSettings.FirstOrDefault(s => s.SettingKey == DefaultWarehouseKey);
            if (defaultSetting != null && defaultSetting.SettingValue == id.ToString())
                return Result<WarehouseDto>.Failure("لا يمكن تعطيل المخزن لأنه المخزن الافتراضي");
        }

        warehouse.Update(
            request.Name,
            request.Phone,
            request.Address,
            request.Notes
        );

        if (request.IsActive != warehouse.IsActive)
        {
            if (request.IsActive) warehouse.Restore();
            else warehouse.MarkAsDeleted();
        }

        _uow.Warehouses.Update(warehouse);
        _uow.SaveChanges();

        _logger.LogInformation("Warehouse updated: {Name} (ID: {Id})", warehouse.Name, warehouse.Id);
        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public Result Delete(int id)
    {
        var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (_uow.WarehouseStocks.Any(ws => ws.WarehouseId == id))
            return Result.Failure("لا يمكن تعطيل المخزن لوجود مخزون مسجل عليه");

        var defaultSetting = _uow.SystemSettings.FirstOrDefault(s => s.SettingKey == DefaultWarehouseKey);
        if (defaultSetting != null && defaultSetting.SettingValue == id.ToString())
            return Result.Failure("لا يمكن تعطيل المخزن لأنه المخزن الافتراضي");

        _uow.Warehouses.SoftDelete(id);
        _uow.SaveChanges();

        _logger.LogInformation("Warehouse soft-deleted: {Id}", id);
        return Result.Success();
    }

    public Result PermanentDelete(int id)
    {
        var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (_uow.WarehouseStocks.Any(ws => ws.WarehouseId == id))
            return Result.Failure("لا يمكن حذف المخزن نهائياً لأنه يحتوي على مخزون");

        var defaultSetting = _uow.SystemSettings.FirstOrDefault(s => s.SettingKey == DefaultWarehouseKey);
        if (defaultSetting != null && defaultSetting.SettingValue == id.ToString())
            return Result.Failure("لا يمكن حذف المخزن نهائياً لأنه المخزن الافتراضي");

        try
        {
            _uow.Warehouses.HardDelete(id);
            _uow.SaveChanges();

            _logger.LogInformation("Warehouse permanently deleted: {Id}", id);
            return Result.Success();
        }
        catch (Exception ex) when (IsDbUpdateException(ex))
        {
            _logger.LogError(ex, "Failed to permanently delete warehouse {Id} due to database constraint", id);
            return Result.Failure("لا يمكن حذف المخزن نهائياً. قد يكون مرتبطاً ببيانات أخرى في النظام.");
        }
    }

    public Result SetDefault(int id)
    {
        var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (!warehouse.IsActive)
            return Result.Failure("لا يمكن تعيين مخزن معطّل كمخزن افتراضي");

        // The "default warehouse" is stored in the SystemSettings table (key "DefaultWarehouse"),
        // not as an IsDefault column on the Warehouse entity. Match that existing concept.
        var setting = _uow.SystemSettings.FirstOrDefault(
            s => s.SettingKey == DefaultWarehouseKey);

        if (setting != null)
        {
            setting.UpdateValue(id.ToString());
            _uow.SystemSettings.Update(setting);
        }
        else
        {
            var newSetting = SystemSetting.Create(
                DefaultWarehouseKey,
                id.ToString(),
                category: "General");
            _uow.SystemSettings.Add(newSetting);
        }

        _uow.SaveChanges();

        _logger.LogInformation("Warehouse {WarehouseId} set as default", id);
        return Result.Success();
    }

    public Result Reactivate(int id)
    {
        try
        {
            var warehouse = _uow.Warehouses.FirstOrDefaultIgnoreFilters(w => w.Id == id);
            if (warehouse == null)
                return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

            warehouse.Restore();
            _uow.SaveChanges();

            _logger.LogInformation("Warehouse reactivated: {Name} (ID: {Id})", warehouse.Name, id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating warehouse {Id}", id);
            return Result.Failure("حدث خطأ أثناء إعادة تنشيط المخزن");
        }
    }

    private static WarehouseDto MapToDto(Warehouse w)
    {
        return new WarehouseDto(
            w.Id,
            w.Name,
            w.Phone,
            w.Address,
            w.Notes,
            w.IsActive,
            w.CreatedByUserName,
            w.UpdatedByUserName
        );
    }

    private static bool IsDbUpdateException(Exception ex)
    {
        var typeName = ex.GetType().FullName ?? "";
        return typeName.Contains("DbUpdateException", StringComparison.Ordinal);
    }
}
