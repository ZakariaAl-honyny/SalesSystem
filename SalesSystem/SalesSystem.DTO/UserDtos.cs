namespace SalesSystem.DTO;

public record UserDto(int Id, string UserName,
    bool MustChangePassword, bool IsLocked, bool IsActive,
    DateTime? LastLoginAt, short LoginAttempts, int? DefaultCashBoxId,
    string? CreatedByUserName = null,
    string? UpdatedByUserName = null)
{
    public string StatusDisplay => IsActive ? (IsLocked ? "مقفل" : "نشط") : "معطل";
}

public record CurrentUserDto(int Id, string UserName);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
