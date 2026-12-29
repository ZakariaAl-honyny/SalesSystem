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
    private readonly BizInterfaces.IUnitService _bll;

    public DirectUnitService(BizInterfaces.IUnitService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<UnitDto>> GetAll(bool includeInactive = false)
    {
        try
        {
            // PagedResult<UnitDto> → IReadOnlyList<UnitDto>
            var r = _bll.GetAll(null, 1, int.MaxValue, includeInactive);
            return r.IsSuccess
                ? Result<IReadOnlyList<UnitDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<UnitDto>>.Failure(r.Error ?? "تعذر تحميل قائمة الوحدات", r.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.GetAll failed");
            return Result<IReadOnlyList<UnitDto>>.Failure("تعذر تحميل قائمة الوحدات", ErrorCodes.InvalidOperation);
        }
    }

    public Result<UnitDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.GetById failed for Id={Id}", id);
            return Result<UnitDto>.Failure("تعذر تحميل بيانات الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public Result<UnitDto> Create(CreateUnitRequest r)
    {
        try
        {
            return _bll.Create(r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.Create failed");
            return Result<UnitDto>.Failure("تعذر إضافة الوحدة", ErrorCodes.InvalidOperation);
        }
    }

    public Result<UnitDto> Update(int id, UpdateUnitRequest r)
    {
        try
        {
            return _bll.Update(id, r);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUnitService.Update failed for Id={Id}", id);
            return Result<UnitDto>.Failure("تعذر تحديث بيانات الوحدة", ErrorCodes.InvalidOperation);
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
            Serilog.Log.Error(ex, "DirectUnitService.Delete failed for Id={Id}", id);
            return Result.Failure("تعذر حذف الوحدة", ErrorCodes.InvalidOperation);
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
            Serilog.Log.Error(ex, "DirectUnitService.Reactivate failed for Id={Id}", id);
            return Result.Failure("تعذر إعادة تنشيط الوحدة", ErrorCodes.InvalidOperation);
        }
    }
}
