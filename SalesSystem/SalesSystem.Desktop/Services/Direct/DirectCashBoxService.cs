using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL cash-box service (in-process, no HTTP).
/// </summary>
public class DirectCashBoxService : ICashBoxDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISessionService _session;

    public DirectCashBoxService(IServiceScopeFactory scopeFactory, ISessionService session)
    {
        _scopeFactory = scopeFactory;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public async Task<Result<IReadOnlyList<CashBoxDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                var result = await bll.GetAllAsync(includeInactive, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<CashBoxDto>>.Success(
                        result.Value?.ToList() ?? new List<CashBoxDto>())
                    : Result<IReadOnlyList<CashBoxDto>>.Failure(
                        result.Error ?? "تعذر تحميل الصناديق.", result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetAllAsync failed");
            return Result<IReadOnlyList<CashBoxDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل الصناديق.");
        }
    }

    public async Task<Result<CashBoxDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetByIdAsync failed for id {Id}", id);
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء تحميل الصندوق.");
        }
    }

    public async Task<Result<CashBoxDto>> CreateAsync(CreateCashBoxRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.CreateAsync(request, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.CreateAsync failed");
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء إضافة الصندوق.");
        }
    }

    public async Task<Result<CashBoxDto>> UpdateAsync(int id, UpdateCashBoxRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.UpdateAsync(id, request, UserId, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.UpdateAsync failed for id {Id}", id);
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء تعديل الصندوق.");
        }
    }

    public async Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.DeactivateAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.DeactivateAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء تعطيل الصندوق.");
        }
    }

    // التحويل بين الصناديق غير مدعوم في هذا الإصدار — الطلب يُرفض دائماً.
    public Task<Result> TransferAsync(CashTransferRequest request, CancellationToken ct = default)
    {
        return Task.FromResult(Result.Failure(
            "التحويل بين الصناديق غير مدعوم في هذا الإصدار — لا يوجد مستند تحويل نقدية بين صندوقين"));
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.RestoreAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.ReactivateAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إعادة تنشيط الصندوق.");
        }
    }

    // G8-N2 — الحركات التفصيلية من نفس مصدر الرصيد في الـBLL (لا منطق في الغلاف — RULE-N11)
    public async Task<Result<IReadOnlyList<CashBoxMovementDto>>> GetMovementsAsync(
        int cashBoxId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
                return await bll.GetMovementsAsync(cashBoxId, from, to, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetMovementsAsync failed for id {Id}", cashBoxId);
            return Result<IReadOnlyList<CashBoxMovementDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل حركات الصندوق.");
        }
    }
}
