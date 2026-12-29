using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IUserDesktopService
{
    Result<IReadOnlyList<UserDto>> GetAll();
    Result<UserDto> GetById(int id);
    Result<UserDto> Create(CreateUserRequest request);
    Result<UserDto> Update(int id, UpdateUserRequest request);
    Result Delete(int id);
    Result<ResetPasswordResponse> ResetPassword(int id);
    Result Reactivate(int id);
}
