using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface IUserService
{
    Result<UserDto> GetById(int id);
    Result<UserDto> GetByUserName(string userName);
    Result<IReadOnlyList<UserDto>> GetAll(bool includeInactive = false);
    Result<UserDto> Create(CreateUserRequest request);
    Result<UserDto> Update(int id, UpdateUserRequest request);
    Result Delete(int id);
    Result PermanentDelete(int id);
    Result Reactivate(int id);

    /// <summary>
    /// Gets the current user's profile with permissions from the assigned role.
    /// </summary>
    Result<CurrentUserDto> GetCurrentUser(int userId);

    /// <summary>
    /// Resets a user's password (admin function) to the default
    /// <see cref="SalesSystem.Common.DefaultCredentials.DefaultPassword"/> and sets MustChangePassword = true.
    /// </summary>
    Result<ResetPasswordResponse> ResetPassword(int id);
}
