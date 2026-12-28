using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;
namespace SalesSystem.Business.Services;

/// <summary>
/// Implementation of the authentication service.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork uow,
        IAuditLogService auditLogService,
        ILogger<AuthService> logger)
    {
        _uow = uow;
        _auditLogService = auditLogService;
        _logger = logger;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Login attempt for user: {UserName}", request.UserName);

            // 1. Find user (ignore query filters so an inactive account is reported as «الحساب معطل»)
            var user = await _uow.Users.FirstOrDefaultIgnoreFiltersAsync(
                u => u.UserName.ToLower() == request.UserName.ToLower().Trim(), ct);

            if (user == null)
            {
                _logger.LogWarning("Login failed: User {UserName} not found", request.UserName);
                return Result<LoginResponse>.Failure("بيانات الاعتماد غير صالحة", ErrorCodes.Unauthorized);
            }

            // 2. Check if account is locked
            if (user.IsLocked)
            {
                _logger.LogWarning("Login failed: User {UserName} account is locked", request.UserName);
                await _auditLogService.LogAsync(user.Id, "LoginFailed_Locked", "User", user.Id,
                    "محاولة دخول لحساب مقفول", null, ct, autoSave: false);
                await _uow.SaveChangesAsync(ct);
                return Result<LoginResponse>.Failure("الحساب مقفول — يرجى الاتصال بالمسؤول", ErrorCodes.AccountLocked);
            }

            // 3. Check if account is active (not soft-deleted)
            if (!user.IsActive)
            {
                _logger.LogWarning("Login failed: User {UserName} is inactive", request.UserName);
                return Result<LoginResponse>.Failure("الحساب معطل", ErrorCodes.Forbidden);
            }

            // 4. Verify password (skip if user has no password yet — passwordless user)
            bool isPasswordValid = !string.IsNullOrWhiteSpace(user.PasswordHash)
                ? BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)
                : true;

            // 5. Record login attempt (always, regardless of success/failure)
            user.RecordLoginAttempt(isPasswordValid);
            await _uow.SaveChangesAsync(ct);

            if (!isPasswordValid)
            {
                _logger.LogWarning("Login failed: Incorrect password for user {UserName} (attempt {LoginAttempts})",
                    request.UserName, user.LoginAttempts);
                await _auditLogService.LogAsync(user.Id, "LoginFailed", "User", user.Id,
                    $"محاولة دخول فاشلة — المحاولة {user.LoginAttempts}", null, ct, autoSave: false);
                await _uow.SaveChangesAsync(ct);

                // المحاولة الخامسة تُقفل الحساب — تُعاد رسالة الإقفال نفسها بدل «بيانات الاعتماد غير صالحة».
                if (user.IsLocked)
                {
                    _logger.LogWarning("Login failed: User {UserName} account locked after {LoginAttempts} failed attempts",
                        request.UserName, user.LoginAttempts);
                    return Result<LoginResponse>.Failure("الحساب مقفول — يرجى الاتصال بالمسؤول", ErrorCodes.AccountLocked);
                }

                return Result<LoginResponse>.Failure("بيانات الاعتماد غير صالحة", ErrorCodes.Unauthorized);
            }

            // 6. Check if password change is required
            if (user.MustChangePassword)
            {
                _logger.LogInformation("Login requires password change for user: {UserName}", request.UserName);
                await _auditLogService.LogAsync(user.Id, "LoginRequiresPasswordChange", "User", user.Id,
                    "تسجيل الدخول يتطلب تغيير كلمة المرور", null, ct, autoSave: false);

                // Return a session token so the client can navigate to password change screen
                string token = Guid.NewGuid().ToString("N");
                var expiresAt = DateTime.UtcNow.AddHours(8);

                await _uow.SaveChangesAsync(ct);

                return Result<LoginResponse>.Success(new LoginResponse(
                    user.Id, user.UserName, IsAdmin: true,
                    token, expiresAt, MustChangePassword: true,
                    IsPasswordless: string.IsNullOrWhiteSpace(user.PasswordHash)));
            }

            // 7. Generate local session token (2-Tier, in-process)
            string sessionToken = Guid.NewGuid().ToString("N");
            var sessionExpiresAt = DateTime.UtcNow.AddHours(8);

            _logger.LogInformation("Login successful for user: {UserName} (Id={UserId})", user.UserName, user.Id);
            await _auditLogService.LogAsync(user.Id, "LoginSuccess", "User", user.Id,
                "تسجيل دخول ناجح", null, ct, autoSave: false);

            // 8. Persist all changes (user session + audit log) atomically
            await _uow.SaveChangesAsync(ct);

            // 9. Return success
            return Result<LoginResponse>.Success(new LoginResponse(
                user.Id, user.UserName, IsAdmin: true,
                sessionToken, sessionExpiresAt, MustChangePassword: false));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during login for user: {UserName}", request.UserName);
            return Result<LoginResponse>.Failure("حدث خطأ أثناء تسجيل الدخول.");
        }
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordRequest request, int userId, CancellationToken ct = default)
    {
        try
        {
            var user = await _uow.Users.GetByIdAsync(userId, ct);
            if (user == null)
            {
                _logger.LogWarning("ChangePassword failed: User {UserId} not found", userId);
                return Result.Failure("المستخدم غير موجود", ErrorCodes.NotFound);
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return Result.Failure("كلمة المرور الجديدة وتأكيدها غير متطابقين", ErrorCodes.ValidationError);
            }

            // Verify current password (skip when user has no password yet or MustChangePassword is required)
            if (!user.MustChangePassword && !string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    _logger.LogWarning("ChangePassword failed: Incorrect current password for user {UserId}", userId);
                    await _auditLogService.LogAsync(userId, "PasswordChangeFailed", "User", userId,
                        "محاولة تغيير كلمة المرور — كلمة المرور الحالية غير صحيحة", null, ct, autoSave: false);
                    await _uow.SaveChangesAsync(ct);
                    return Result.Failure("كلمة المرور الحالية غير صحيحة", ErrorCodes.Unauthorized);
                }
            }
            else
            {
                _logger.LogInformation("ChangePassword: Skipping current password verification for user {UserId} (MustChangePassword={MustChange})", userId, user.MustChangePassword);
            }

            string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12);
            user.ChangePassword(newPasswordHash);

            _logger.LogInformation("Password changed for user {UserId}", userId);
            await _auditLogService.LogAsync(userId, "PasswordChanged", "User", userId,
                "تم تغيير كلمة المرور بنجاح", null, ct, autoSave: false);

            // Persist all changes (user state + audit log) atomically
            await _uow.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", userId);
            return Result.Failure("حدث خطأ أثناء تغيير كلمة المرور.");
        }
    }
}
