using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة تسويات المخزون — يفوّض كل المنطق إلى IInventoryAdjustmentService في طبقة الأعمال.
/// </summary>
public class DirectInventoryAdjustmentService : IInventoryAdjustmentDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISessionService _session;

    public DirectInventoryAdjustmentService(IServiceScopeFactory scopeFactory, ISessionService session)
    {
        _scopeFactory = scopeFactory;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public async Task<Result<IReadOnlyList<InventoryAdjustmentDto>>> GetAllAsync(
        bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // ملاحظة: خدمة الأعمال تُصفّي الملغاة ما لم يُطلب includeInactive.
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                var result = await bll.GetAllAsync(includeInactive, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<InventoryAdjustmentDto>>.Success(result.Value!)
                    : Result<IReadOnlyList<InventoryAdjustmentDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة تسويات المخزون");
            return Result<IReadOnlyList<InventoryAdjustmentDto>>.Failure("تعذر تحميل قائمة تسويات المخزون");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                return await bll.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر تحميل تسوية المخزون");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> CreateAsync(
        CreateInventoryAdjustmentRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                return await bll.CreateAsync(request, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء تسوية مخزون");
            return Result<InventoryAdjustmentDto>.Failure("تعذر إنشاء تسوية المخزون");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                return await bll.PostAsync(id, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل تسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر ترحيل تسوية المخزون");
        }
    }

    public async Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                return await bll.CancelAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء تسوية المخزون {AdjustmentId}", id);
            return Result.Failure("تعذر إلغاء تسوية المخزون");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> AddLineAsync(
        int id, AddInventoryAdjustmentLineRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IInventoryAdjustmentService>();
                return await bll.AddLineAsync(adjustmentId: id, request, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إضافة صنف لتسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر إضافة صنف لتسوية المخزون");
        }
    }
}
