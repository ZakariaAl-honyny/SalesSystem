using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة المستودعات — يستدعي طبقة الأعمال (المستودعات + المخزون) داخل نفس العملية (بدون HTTP).
/// </summary>
public class DirectWarehouseService : IWarehouseDesktopService
{
    private readonly BizInterfaces.IWarehouseService _warehouses;
    private readonly BizInterfaces.IInventoryService _inventory;

    public DirectWarehouseService(
        BizInterfaces.IWarehouseService warehouses,
        BizInterfaces.IInventoryService inventory)
    {
        _warehouses = warehouses;
        _inventory = inventory;
    }

    public Result<IReadOnlyList<WarehouseDto>> GetAll(bool includeInactive = false)
    {
        try
        {
            // PagedResult<WarehouseDto> → IReadOnlyList<WarehouseDto>
            var r = _warehouses.GetAll(null, 1, int.MaxValue, includeInactive);
            return r.IsSuccess
                ? Result<IReadOnlyList<WarehouseDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<WarehouseDto>>.Failure(r.Error ?? "تعذر تحميل قائمة المستودعات", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetAll failed");
            return Result<IReadOnlyList<WarehouseDto>>.Failure("تعذر تحميل قائمة المستودعات", ErrorCodes.InvalidOperation);
        }
    }

    public Result<WarehouseDto> GetById(int id)
    {
        try
        {
            return _warehouses.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetById failed for Id={Id}", id);
            return Result<WarehouseDto>.Failure("تعذر تحميل بيانات المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public Result<IReadOnlyList<WarehouseStockDto>> GetStock(int warehouseId)
    {
        try
        {
            // IEnumerable<WarehouseStockDto> → IReadOnlyList<WarehouseStockDto>
            var r = _inventory.GetWarehouseStock(warehouseId, null);
            return r.IsSuccess
                ? Result<IReadOnlyList<WarehouseStockDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<WarehouseStockDto>>.Failure(r.Error ?? "تعذر تحميل أرصدة المستودع", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetStock failed for WarehouseId={WarehouseId}", warehouseId);
            return Result<IReadOnlyList<WarehouseStockDto>>.Failure("تعذر تحميل أرصدة المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public Result<WarehouseDto> Create(CreateWarehouseRequest r)
    {
        try
        {
            return _warehouses.Create(r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.Create failed");
            return Result<WarehouseDto>.Failure("تعذر إضافة المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public Result<WarehouseDto> Update(int id, UpdateWarehouseRequest r)
    {
        try
        {
            return _warehouses.Update(id, r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.Update failed for Id={Id}", id);
            return Result<WarehouseDto>.Failure("تعذر تحديث بيانات المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public Result SetDefault(int id)
    {
        try
        {
            return _warehouses.SetDefault(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.SetDefault failed for Id={Id}", id);
            return Result.Failure("تعذر تعيين المستودع الافتراضي", ErrorCodes.InvalidOperation);
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            return _warehouses.Reactivate(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.Reactivate failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تنشيط المستودع", ErrorCodes.InvalidOperation);
        }
    }
}
