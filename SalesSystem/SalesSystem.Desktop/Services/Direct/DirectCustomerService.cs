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
    private readonly BizInterfaces.ICustomerService _bll;
    private readonly ISessionService _session;

    public DirectCustomerService(BizInterfaces.ICustomerService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<CustomerDto>> GetAll(
        string? search = null, bool includeInactive = false)
    {
        try
        {
            // PagedResult<CustomerDto> → IReadOnlyList<CustomerDto>
            var r = _bll.GetAll(search, 1, int.MaxValue, includeInactive);
            return r.IsSuccess
                ? Result<IReadOnlyList<CustomerDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<CustomerDto>>.Failure(r.Error ?? "تعذر تحميل قائمة العملاء", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.GetAll failed");
            return Result<IReadOnlyList<CustomerDto>>.Failure("تعذر تحميل قائمة العملاء", ErrorCodes.InvalidOperation);
        }
    }

    public Result<CustomerDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.GetById failed for Id={Id}", id);
            return Result<CustomerDto>.Failure("تعذر تحميل بيانات العميل", ErrorCodes.InvalidOperation);
        }
    }

    public Result<CustomerDto> Create(CreateCustomerRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.Create failed");
            return Result<CustomerDto>.Failure("تعذر إضافة العميل", ErrorCodes.InvalidOperation);
        }
    }

    public Result<CustomerDto> Update(int id, UpdateCustomerRequest r)
    {
        try
        {
            return _bll.Update(id, r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.Update failed for Id={Id}", id);
            return Result<CustomerDto>.Failure("تعذر تحديث بيانات العميل", ErrorCodes.InvalidOperation);
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            return _bll.Delete(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.Deactivate failed for Id={Id}", id);
            return Result.Failure("تعذر تعطيل العميل", ErrorCodes.InvalidOperation);
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            return _bll.Reactivate(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCustomerService.Reactivate failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تفعيل العميل", ErrorCodes.InvalidOperation);
        }
    }
}
