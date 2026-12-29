using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة وحدات القياس — يستدعي طبقة الأعمال داخل نفس العملية (بدون HTTP).
/// </summary>
public class DirectUnitService : IUnitDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectUnitService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<UnitDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // PagedResult<UnitDto> → IReadOnlyList<UnitDto>
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                var r = await bll.GetAllAsync(null, 1, int.MaxValue, includeInactive, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<UnitDto>>.Success(r.Value!.Items.ToList())
                    : Result<IReadOnlyList<UnitDto>>.Failure(r.Error ?? "تعذر تحميل قائمة الوحدات", r.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.GetAllAsync failed");
            return Result<IReadOnlyList<UnitDto>>.Failure("تعذر تحميل قائمة الوحدات", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<UnitDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                return await bll.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.GetByIdAsync failed for Id={Id}", id);
            return Result<UnitDto>.Failure("تعذر تحميل بيانات الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<UnitDto>> CreateAsync(CreateUnitRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                return await bll.CreateAsync(r, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.CreateAsync failed");
            return Result<UnitDto>.Failure("تعذر إضافة الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<UnitDto>> UpdateAsync(int id, UpdateUnitRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                return await bll.UpdateAsync(id, r, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.UpdateAsync failed for Id={Id}", id);
            return Result<UnitDto>.Failure("تعذر تحديث بيانات الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                return await bll.DeleteAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.DeleteAsync failed for Id={Id}", id);
            return Result.Failure("تعذر حذف الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IUnitService>();
                return await bll.ReactivateAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.ReactivateAsync failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تنشيط الوحدة", ErrorCodes.InvalidOperation);
        }
    }
}
