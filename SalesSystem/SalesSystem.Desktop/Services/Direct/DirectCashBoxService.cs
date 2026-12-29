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
    private readonly BizInterfaces.ICashBoxService _bll;
    private readonly ISessionService _session;

    public DirectCashBoxService(BizInterfaces.ICashBoxService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<CashBoxDto>> GetAll(bool includeInactive = false)
    {
        try
        {
            var result = _bll.GetAll(includeInactive);
            return result.IsSuccess
                ? Result<IReadOnlyList<CashBoxDto>>.Success(
                    result.Value?.ToList() ?? new List<CashBoxDto>())
                : Result<IReadOnlyList<CashBoxDto>>.Failure(
                    result.Error ?? "تعذر تحميل الصناديق.", result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetAllAsync failed");
            return Result<IReadOnlyList<CashBoxDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل الصناديق.");
        }
    }

    public Result<CashBoxDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetByIdAsync failed for id {Id}", id);
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء تحميل الصندوق.");
        }
    }

    public Result<CashBoxDto> Create(CreateCashBoxRequest request)
    {
        try
        {
            return _bll.Create(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.CreateAsync failed");
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء إضافة الصندوق.");
        }
    }

    public Result<CashBoxDto> Update(int id, UpdateCashBoxRequest request)
    {
        try
        {
            return _bll.Update(id, request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.UpdateAsync failed for id {Id}", id);
            return Result<CashBoxDto>.Failure("حدث خطأ غير متوقع أثناء تعديل الصندوق.");
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            return _bll.Deactivate(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.DeactivateAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء تعطيل الصندوق.");
        }
    }

    // التحويل بين الصناديق غير مدعوم في هذا الإصدار — الطلب يُرفض دائماً.
    public Result Transfer(CashTransferRequest request)
    {
        return Result.Failure(
            "التحويل بين الصناديق غير مدعوم في هذا الإصدار — لا يوجد مستند تحويل نقدية بين صندوقين");
    }

    public Result Reactivate(int id)
    {
        try
        {
            return _bll.Restore(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.ReactivateAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إعادة تنشيط الصندوق.");
        }
    }

    // G8-N2 — الحركات التفصيلية من نفس مصدر الرصيد في الـBLL (لا منطق في الغلاف — RULE-N11)
    public Result<IReadOnlyList<CashBoxMovementDto>> GetMovements(
        int cashBoxId, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            return _bll.GetMovements(cashBoxId, from, to);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashBoxService.GetMovementsAsync failed for id {Id}", cashBoxId);
            return Result<IReadOnlyList<CashBoxMovementDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل حركات الصندوق.");
        }
    }
}
