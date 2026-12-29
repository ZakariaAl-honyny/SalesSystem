using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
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
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectWarehouseService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<WarehouseDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // PagedResult<WarehouseDto> → IReadOnlyList<WarehouseDto>
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                var r = await warehouses.GetAllAsync(null, 1, int.MaxValue, includeInactive, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<WarehouseDto>>.Success(r.Value!.Items.ToList())
                    : Result<IReadOnlyList<WarehouseDto>>.Failure(r.Error ?? "تعذر تحميل قائمة المستودعات", r.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetAllAsync failed");
            return Result<IReadOnlyList<WarehouseDto>>.Failure("تعذر تحميل قائمة المستودعات", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<WarehouseDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                return await warehouses.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetByIdAsync failed for Id={Id}", id);
            return Result<WarehouseDto>.Failure("تعذر تحميل بيانات المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<IReadOnlyList<WarehouseStockDto>>> GetStockAsync(int warehouseId, CancellationToken ct = default)
    {
        try
        {
            // IEnumerable<WarehouseStockDto> → IReadOnlyList<WarehouseStockDto>
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var inventory = sp.GetRequiredService<BizInterfaces.IInventoryService>();
                var r = await inventory.GetWarehouseStockAsync(warehouseId, null, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<WarehouseStockDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<WarehouseStockDto>>.Failure(r.Error ?? "تعذر تحميل أرصدة المستودع", r.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.GetStockAsync failed for WarehouseId={WarehouseId}", warehouseId);
            return Result<IReadOnlyList<WarehouseStockDto>>.Failure("تعذر تحميل أرصدة المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<WarehouseDto>> CreateAsync(CreateWarehouseRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                return await warehouses.CreateAsync(r, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.CreateAsync failed");
            return Result<WarehouseDto>.Failure("تعذر إضافة المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<WarehouseDto>> UpdateAsync(int id, UpdateWarehouseRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                return await warehouses.UpdateAsync(id, r, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.UpdateAsync failed for Id={Id}", id);
            return Result<WarehouseDto>.Failure("تعذر تحديث بيانات المستودع", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> SetDefaultAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                return await warehouses.SetDefaultAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.SetDefaultAsync failed for Id={Id}", id);
            return Result.Failure("تعذر تعيين المستودع الافتراضي", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var warehouses = sp.GetRequiredService<BizInterfaces.IWarehouseService>();
                return await warehouses.ReactivateAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectWarehouseService.ReactivateAsync failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تنشيط المستودع", ErrorCodes.InvalidOperation);
        }
    }
}
