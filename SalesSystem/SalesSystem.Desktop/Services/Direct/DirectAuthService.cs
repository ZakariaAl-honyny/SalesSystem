using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL authentication service (in-process, no HTTP).
/// </summary>
public class DirectAuthService : IAuthDesktopService
{
    private readonly BizInterfaces.IAuthService _bll;
    private readonly ISessionService _session;

    public DirectAuthService(BizInterfaces.IAuthService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<LoginResponse> Login(LoginRequest request)
    {
        try
        {
            return _bll.Login(request);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectAuthService.Login failed");
            return Result<LoginResponse>.Failure("حدث خطأ غير متوقع أثناء تسجيل الدخول.");
        }
    }

    public Result ChangePassword(ChangePasswordRequest request)
    {
        try
        {
            return _bll.ChangePassword(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectAuthService.ChangePassword failed");
            return Result.Failure("حدث خطأ غير متوقع أثناء تغيير كلمة المرور.");
        }
    }

    public Result ChangePassword(ChangePasswordRequest request, int userId)
    {
        try
        {
            return _bll.ChangePassword(request, userId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectAuthService.ChangePassword(userId) failed for userId {UserId}", userId);
            return Result.Failure("حدث خطأ غير متوقع أثناء تغيير كلمة المرور.");
        }
    }
}
