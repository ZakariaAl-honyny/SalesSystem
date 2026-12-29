using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة المستخدمين — يستدعي خدمات طبقة الأعمال داخل نفس العملية.
/// </summary>
public class DirectUserService : IUserDesktopService
{
    private readonly BizInterfaces.IUserService _bll;

    public DirectUserService(BizInterfaces.IUserService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<UserDto>> GetAll()
    {
        try
        {
            return _bll.GetAll(includeInactive: true);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.GetAll failed");
            return Result<IReadOnlyList<UserDto>>.Failure("حدث خطأ أثناء جلب قائمة المستخدمين");
        }
    }

    public Result<UserDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.GetById failed for id {Id}", id);
            return Result<UserDto>.Failure("حدث خطأ أثناء جلب بيانات المستخدم");
        }
    }

    public Result<UserDto> Create(CreateUserRequest request)
    {
        try
        {
            return _bll.Create(request);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.Create failed");
            return Result<UserDto>.Failure("حدث خطأ أثناء إنشاء المستخدم");
        }
    }

    public Result<UserDto> Update(int id, UpdateUserRequest request)
    {
        try
        {
            return _bll.Update(id, request);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.Update failed for id {Id}", id);
            return Result<UserDto>.Failure("حدث خطأ أثناء تحديث بيانات المستخدم");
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
            Serilog.Log.Error(ex, "DirectUserService.Delete failed for id {Id}", id);
            return Result.Failure("حدث خطأ أثناء حذف المستخدم");
        }
    }

    public Result<ResetPasswordResponse> ResetPassword(int id)
    {
        try
        {
            return _bll.ResetPassword(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.ResetPassword failed for id {Id}", id);
            return Result<ResetPasswordResponse>.Failure("حدث خطأ أثناء إعادة تعيين كلمة المرور");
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
            Serilog.Log.Error(ex, "DirectUserService.Reactivate failed for id {Id}", id);
            return Result.Failure("حدث خطأ أثناء إعادة تنشيط المستخدم");
        }
    }
}
