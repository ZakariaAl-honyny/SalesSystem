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

    public async Task<Result<WarehouseDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
        if (warehouse == null)
            return Result<WarehouseDto>.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public async Task<Result<PagedResult<WarehouseDto>>> GetAllAsync(string? search, int page, int pageSize, bool includeInactive = false, CancellationToken ct = default)
    {
        System.Linq.Expressions.Expression<System.Func<Warehouse, bool>>? predicate = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search;
            predicate = w => w.Name.Contains(s);
        }

        var (items, total) = await _uow.Warehouses.GetPagedAsync(
            predicate, q => q.OrderBy(w => w.Name), page, pageSize, ct, includeInactive);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<WarehouseDto>>.Success(PagedResult<WarehouseDto>.Create(dtos, total, page, pageSize));
    }

    public async Task<Result<WarehouseDto>> CreateAsync(CreateWarehouseRequest request, CancellationToken ct)
    {
        if (await _uow.Warehouses.AnyAsync(w => w.Name == request.Name, ct))
            return Result<WarehouseDto>.Failure("اسم المخزن مستخدم بالفعل", ErrorCodes.DuplicateEntry);

        var warehouse = Warehouse.Create(
            request.Name,
            request.Phone,
            request.Address,
            request.Notes
        );

        await _uow.Warehouses.AddAsync(warehouse, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Warehouse created: {Name} (ID: {Id})", warehouse.Name, warehouse.Id);
        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public async Task<Result<WarehouseDto>> UpdateAsync(int id, UpdateWarehouseRequest request, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
        if (warehouse == null)
            return Result<WarehouseDto>.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (await _uow.Warehouses.AnyAsync(w => w.Name == request.Name && w.Id != id, ct))
            return Result<WarehouseDto>.Failure("اسم المخزن مستخدم بالفعل", ErrorCodes.DuplicateEntry);

        if (!request.IsActive && warehouse.IsActive)
        {
            if (await _uow.WarehouseStocks.AnyAsync(ws => ws.WarehouseId == id, ct))
                return Result<WarehouseDto>.Failure("لا يمكن تعطيل المخزن لوجود مخزون مسجل عليه");

            var defaultSetting = await _uow.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == DefaultWarehouseKey, ct);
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

        await _uow.Warehouses.UpdateAsync(warehouse, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Warehouse updated: {Name} (ID: {Id})", warehouse.Name, warehouse.Id);
        return Result<WarehouseDto>.Success(MapToDto(warehouse));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (await _uow.WarehouseStocks.AnyAsync(ws => ws.WarehouseId == id, ct))
            return Result.Failure("لا يمكن تعطيل المخزن لوجود مخزون مسجل عليه");

        var defaultSetting = await _uow.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == DefaultWarehouseKey, ct);
        if (defaultSetting != null && defaultSetting.SettingValue == id.ToString())
            return Result.Failure("لا يمكن تعطيل المخزن لأنه المخزن الافتراضي");

        await _uow.Warehouses.SoftDeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Warehouse soft-deleted: {Id}", id);
        return Result.Success();
    }

    public async Task<Result> PermanentDeleteAsync(int id, CancellationToken ct)
    {
        var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (await _uow.WarehouseStocks.AnyAsync(ws => ws.WarehouseId == id, ct))
            return Result.Failure("لا يمكن حذف المخزن نهائياً لأنه يحتوي على مخزون");

        var defaultSetting = await _uow.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == DefaultWarehouseKey, ct);
        if (defaultSetting != null && defaultSetting.SettingValue == id.ToString())
            return Result.Failure("لا يمكن حذف المخزن نهائياً لأنه المخزن الافتراضي");

        try
        {
            await _uow.Warehouses.HardDeleteAsync(id, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Warehouse permanently deleted: {Id}", id);
            return Result.Success();
        }
        catch (Exception ex) when (IsDbUpdateException(ex))
        {
            _logger.LogError(ex, "Failed to permanently delete warehouse {Id} due to database constraint", id);
            return Result.Failure("لا يمكن حذف المخزن نهائياً. قد يكون مرتبطاً ببيانات أخرى في النظام.");
        }
    }

    public async Task<Result> SetDefaultAsync(int id, CancellationToken ct = default)
    {
        var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
        if (warehouse == null)
            return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

        if (!warehouse.IsActive)
            return Result.Failure("لا يمكن تعيين مخزن معطّل كمخزن افتراضي");

        // The "default warehouse" is stored in the SystemSettings table (key "DefaultWarehouse"),
        // not as an IsDefault column on the Warehouse entity. Match that existing concept.
        var setting = await _uow.SystemSettings.FirstOrDefaultAsync(
            s => s.SettingKey == DefaultWarehouseKey, ct);

        if (setting != null)
        {
            setting.UpdateValue(id.ToString());
            await _uow.SystemSettings.UpdateAsync(setting, ct);
        }
        else
        {
            var newSetting = SystemSetting.Create(
                DefaultWarehouseKey,
                id.ToString(),
                category: "General");
            await _uow.SystemSettings.AddAsync(newSetting, ct);
        }

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Warehouse {WarehouseId} set as default", id);
        return Result.Success();
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct)
    {
        try
        {
            var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(w => w.Id == id, ct);
            if (warehouse == null)
                return Result.Failure("المخزن غير موجود", ErrorCodes.NotFound);

            warehouse.Restore();
            await _uow.SaveChangesAsync(ct);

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
