using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة العملاء — يستدعي طبقة الأعمال داخل نفس العملية (بدون HTTP).
/// </summary>
public class DirectCustomerService : ICustomerDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISessionService _session;

    public DirectCustomerService(IServiceScopeFactory scopeFactory, ISessionService session)
    {
        _scopeFactory = scopeFactory;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public async Task<Result<IReadOnlyList<CustomerDto>>> GetAllAsync(
        string? search = null, bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // PagedResult<CustomerDto> → IReadOnlyList<CustomerDto>
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                var r = await bll.GetAllAsync(search, 1, int.MaxValue, includeInactive, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<CustomerDto>>.Success(r.Value!.Items.ToList())
                    : Result<IReadOnlyList<CustomerDto>>.Failure(r.Error ?? "تعذر تحميل قائمة العملاء", r.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.GetAllAsync failed");
            return Result<IReadOnlyList<CustomerDto>>.Failure("تعذر تحميل قائمة العملاء", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<CustomerDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                return await bll.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.GetByIdAsync failed for Id={Id}", id);
            return Result<CustomerDto>.Failure("تعذر تحميل بيانات العميل", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                return await bll.CreateAsync(r, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.CreateAsync failed");
            return Result<CustomerDto>.Failure("تعذر إضافة العميل", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result<CustomerDto>> UpdateAsync(int id, UpdateCustomerRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                return await bll.UpdateAsync(id, r, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.UpdateAsync failed for Id={Id}", id);
            return Result<CustomerDto>.Failure("تعذر تحديث بيانات العميل", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                return await bll.DeleteAsync(id, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.DeactivateAsync failed for Id={Id}", id);
            return Result.Failure("تعذر تعطيل العميل", ErrorCodes.InvalidOperation);
        }
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                return await bll.ReactivateAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.ReactivateAsync failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تفعيل العميل", ErrorCodes.InvalidOperation);
        }
    }
}
