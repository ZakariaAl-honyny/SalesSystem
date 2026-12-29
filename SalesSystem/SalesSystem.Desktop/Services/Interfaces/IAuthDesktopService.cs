using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IAuthDesktopService
{
    Result<LoginResponse> Login(LoginRequest request);
    Result ChangePassword(ChangePasswordRequest request);
    Result ChangePassword(ChangePasswordRequest request, int userId);
}
