using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة مرتجعات الشراء — يفوّض كل المنطق إلى IPurchaseReturnService في طبقة الأعمال.
/// </summary>
public class DirectPurchaseReturnService : IPurchaseReturnDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISessionService _session;

    public DirectPurchaseReturnService(IServiceScopeFactory scopeFactory, ISessionService session)
    {
        _scopeFactory = scopeFactory;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public async Task<Result<IReadOnlyList<PurchaseReturnDto>>> GetAllAsync(
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        int? supplierId = null,
        bool includeInactive = false,
        CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IPurchaseReturnService>();
                var result = await bll.GetAllAsync(
                    supplierId: supplierId,
                    page: 1,
                    pageSize: int.MaxValue,
                    includeInactive: includeInactive,
                    search: search,
                    from: from,
                    to: to,
                    ct: ct);

                return result.IsSuccess
                    ? Result<IReadOnlyList<PurchaseReturnDto>>.Success(result.Value!.Items.ToList())
                    : Result<IReadOnlyList<PurchaseReturnDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة مرتجعات الشراء");
            return Result<IReadOnlyList<PurchaseReturnDto>>.Failure("تعذر تحميل قائمة مرتجعات الشراء");
        }
    }

    public async Task<Result<PurchaseReturnDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IPurchaseReturnService>();
                return await bll.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل مرتجع الشراء {ReturnId}", id);
            return Result<PurchaseReturnDto>.Failure("تعذر تحميل مرتجع الشراء");
        }
    }

    public async Task<Result<PurchaseReturnDto>> CreateAsync(CreatePurchaseReturnRequest r, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IPurchaseReturnService>();
                return await bll.CreateAsync(r, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء مرتجع الشراء");
            return Result<PurchaseReturnDto>.Failure("تعذر إنشاء مرتجع الشراء");
        }
    }

    public async Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var result = await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IPurchaseReturnService>();
                return await bll.PostAsync(id, UserId, ct);
            });
            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل مرتجع الشراء {ReturnId}", id);
            return Result.Failure("تعذر ترحيل مرتجع الشراء");
        }
    }

    public async Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var result = await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IPurchaseReturnService>();
                return await bll.CancelAsync(id, UserId, ct);
            });
            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء مرتجع الشراء {ReturnId}", id);
            return Result.Failure("تعذر إلغاء مرتجع الشراء");
        }
    }
}
