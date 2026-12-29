using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة الموردين — يستدعي طبقة الأعمال داخل نفس العملية (بدون HTTP).
/// </summary>
public class DirectSupplierService : ISupplierDesktopService
{
    private readonly BizInterfaces.ISupplierService _bll;
    private readonly ISessionService _session;

    public DirectSupplierService(BizInterfaces.ISupplierService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<SupplierDto>> GetAll(
        string? search = null, bool includeInactive = false)
    {
        try
        {
            // PagedResult<SupplierDto> → IReadOnlyList<SupplierDto>
            var r = _bll.GetAll(search, 1, int.MaxValue, includeInactive);
            return r.IsSuccess
                ? Result<IReadOnlyList<SupplierDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<SupplierDto>>.Failure(r.Error ?? "تعذر تحميل قائمة الموردين", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierService.GetAll failed");
            return Result<IReadOnlyList<SupplierDto>>.Failure("تعذر تحميل قائمة الموردين", ErrorCodes.InvalidOperation);
        }
    }

    public Result<SupplierDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierService.GetById failed for Id={Id}", id);
            return Result<SupplierDto>.Failure("تعذر تحميل بيانات المورد", ErrorCodes.InvalidOperation);
        }
    }

    public Result<SupplierDto> Create(CreateSupplierRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierService.Create failed");
            return Result<SupplierDto>.Failure("تعذر إضافة المورد", ErrorCodes.InvalidOperation);
        }
    }

    public Result<SupplierDto> Update(int id, UpdateSupplierRequest r)
    {
        try
        {
            return _bll.Update(id, r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierService.Update failed for Id={Id}", id);
            return Result<SupplierDto>.Failure("تعذر تحديث بيانات المورد", ErrorCodes.InvalidOperation);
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
            Serilog.Log.Error(ex, "DirectSupplierService.Deactivate failed for Id={Id}", id);
            return Result.Failure("تعذر تعطيل المورد", ErrorCodes.InvalidOperation);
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
            Serilog.Log.Error(ex, "DirectSupplierService.Reactivate failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تفعيل المورد", ErrorCodes.InvalidOperation);
        }
    }
}
