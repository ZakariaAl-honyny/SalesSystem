using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL expense service (in-process, no HTTP).
/// </summary>
public class DirectExpenseService : IExpenseDesktopService
{
    private readonly BizInterfaces.IExpenseService _bll;
    private readonly ISessionService _session;

    public DirectExpenseService(BizInterfaces.IExpenseService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<ExpenseDto>> GetAll(
        string? search = null, DateTime? from = null, DateTime? to = null,
        bool includeInactive = false)
    {
        try
        {
            var result = _bll.GetAll(search, from, to, 1, int.MaxValue, includeInactive);
            return result.IsSuccess
                ? Result<IReadOnlyList<ExpenseDto>>.Success(
                    result.Value?.Items.ToList() ?? new List<ExpenseDto>())
                : Result<IReadOnlyList<ExpenseDto>>.Failure(
                    result.Error ?? "تعذر تحميل المصروفات.", result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.GetAllAsync failed");
            return Result<IReadOnlyList<ExpenseDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل المصروفات.");
        }
    }

    public Result<ExpenseDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.GetByIdAsync failed for id {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ غير متوقع أثناء تحميل المصروف.");
        }
    }

    public Result<ExpenseDto> Create(CreateExpenseRequest request)
    {
        try
        {
            return _bll.Create(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.CreateAsync failed");
            return Result<ExpenseDto>.Failure("حدث خطأ غير متوقع أثناء إضافة المصروف.");
        }
    }

    public Result<ExpenseDto> Update(int id, UpdateExpenseRequest request)
    {
        try
        {
            return _bll.Update(id, request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.UpdateAsync failed for id {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ غير متوقع أثناء تعديل المصروف.");
        }
    }

    public Result Delete(int id)
    {
        try
        {
            return _bll.Delete(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.DeleteAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء حذف المصروف.");
        }
    }

    public Result<ExpenseDto> Post(int id)
    {
        try
        {
            return _bll.Post(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.PostAsync failed for id {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ غير متوقع أثناء ترحيل المصروف.");
        }
    }

    public Result<ExpenseDto> Cancel(int id)
    {
        try
        {
            return _bll.Cancel(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectExpenseService.CancelAsync failed for id {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ غير متوقع أثناء إلغاء المصروف.");
        }
    }
}
