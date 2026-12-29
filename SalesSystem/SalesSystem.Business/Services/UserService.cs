using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Exceptions;
namespace SalesSystem.Business.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<UserService> _logger;
    private readonly ICurrentUserProvider? _currentUser;

    public UserService(
        IUnitOfWork uow,
        IAuditLogService auditLogService,
        ILogger<UserService> logger,
        ICurrentUserProvider? currentUser = null)
    {
        _uow = uow;
        _auditLogService = auditLogService;
        _logger = logger;
        _currentUser = currentUser;
    }

    private int CurrentUserId => _currentUser?.UserId ?? 0;

    private bool IsLastActiveUser(int userId)
        => _uow.Users.CountIgnoreFilters(u => u.IsActive && u.Id != userId) == 0;

    public Result<UserDto> GetById(int id)
    {
        var user = _uow.Users.FirstOrDefaultIgnoreFilters(u => u.Id == id);
        if (user == null)
            return Result<UserDto>.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

        return Result<UserDto>.Success(MapToDto(user));
    }

    public Result<UserDto> GetByUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return Result<UserDto>.Failure("اسم المستخدم مطلوب", ErrorCodes.ValidationError);

        var user = _uow.Users.FirstOrDefaultIgnoreFilters(
            u => u.UserName == userName);
        if (user == null)
            return Result<UserDto>.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

        return Result<UserDto>.Success(MapToDto(user));
    }

    public Result<IReadOnlyList<UserDto>> GetAll(bool includeInactive = false)
    {
        List<User> users;
        if (includeInactive)
        {
            users = _uow.Users.ToListIgnoreFilters();
        }
        else
        {
            users = _uow.Users.ToList();
        }

        var dtos = users.Select(MapToDto).OrderByDescending(x => x.Id).ToList();
        return Result<IReadOnlyList<UserDto>>.Success(dtos);
    }

    public Result<UserDto> Create(CreateUserRequest request)
    {
        // حارس مبكر: اسم المستخدم مطلوب — قبل أي وصول لخصائص الطلب (TASK-094).
        if (request is null || string.IsNullOrWhiteSpace(request.UserName))
            return Result<UserDto>.Failure("اسم المستخدم مطلوب", ErrorCodes.ValidationError);

        try
        {
            // 1. Check duplicate username
            var duplicateExists = _uow.Users.AnyIgnoreFilters(
                u => u.UserName.ToLower() == request.UserName.ToLower().Trim());
            if (duplicateExists)
            {
                return Result<UserDto>.Failure("اسم المستخدم موجود بالفعل", ErrorCodes.DuplicateEntry);
            }

            // 2. الهاش دائماً لكلمة المرور الافتراضية من البيت الواحد (TASK-094) مع إلزام التغيير عند أول دخول.
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(User.DefaultPassword, workFactor: 12);

            // 3. Create user
            var user = User.CreateWithPassword(
                request.UserName,
                passwordHash,
                mustChangePassword: true
            );

            _uow.Users.Add(user);
            _uow.SaveChanges();

            _logger.LogInformation("Created new user: {UserName} (Id={UserId})",
                user.UserName, user.Id);

            return Result<UserDto>.Success(MapToDto(user));
        }
        catch (DomainException ex)
        {
            return Result<UserDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating user");
            return Result<UserDto>.Failure("حدث خطأ أثناء إضافة المستخدم.");
        }
    }

    public Result<UserDto> Update(int id, UpdateUserRequest request)
    {
        try
        {
            var user = _uow.Users.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (user == null)
                return Result<UserDto>.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

            // حارس التعطيل: لا يُعطَّل المستخدم الحالي ولا آخر مستخدم نشط في النظام.
            if (request.IsActive == false)
            {
                if (id == CurrentUserId)
                    return Result<UserDto>.Failure("لا يمكن تعطيل حساب المستخدم الحالي", ErrorCodes.Forbidden);
                if (user.IsActive && IsLastActiveUser(id))
                    return Result<UserDto>.Failure("لا يمكن تعطيل آخر مستخدم نشط في النظام", ErrorCodes.Forbidden);
            }

            // Update user
            user.Update();

            // Update lock state
            if (request.IsLocked.HasValue)
            {
                if (request.IsLocked.Value) user.Lock();
                else user.Unlock();
            }

            // Update active/inactive state
            if (request.IsActive.HasValue)
            {
                if (request.IsActive.Value) user.Activate();
                else user.Deactivate();
            }

            // كلمة المرور لا تُغيَّر من التعديل إطلاقاً (TASK-094 — قرار المالك 2026-12-29):
            // التغيير فقط من شاشة تغيير كلمة المرور أو إعادة التعيين الإدارية (ResetPassword).

            _uow.SaveChanges();
            _logger.LogInformation("Updated user: {UserName} (Id={UserId})",
                user.UserName, user.Id);

            return Result<UserDto>.Success(MapToDto(user));
        }
        catch (DomainException ex)
        {
            return Result<UserDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user {Id}", id);
            return Result<UserDto>.Failure("حدث خطأ أثناء تحديث بيانات المستخدم.");
        }
    }

    public Result Delete(int id)
    {
        try
        {
            var user = _uow.Users.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (user == null)
                return Result.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

            // حارس الحذف/التعطيل: لا يُحذف المستخدم الحالي ولا آخر مستخدم نشط في النظام.
            if (id == CurrentUserId)
                return Result.Failure("لا يمكن حذف حساب المستخدم الحالي", ErrorCodes.Forbidden);
            if (user.IsActive && IsLastActiveUser(id))
                return Result.Failure("لا يمكن حذف آخر مستخدم نشط في النظام", ErrorCodes.Forbidden);

            _uow.Users.SoftDelete(id);
            _uow.SaveChanges();

            _logger.LogInformation("Deactivated user: {UserName} (Id={UserId})", user.UserName, user.Id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user {Id}", id);
            return Result.Failure("حدث خطأ أثناء تعطيل المستخدم.");
        }
    }

    public Result PermanentDelete(int id)
    {
        _logger.LogWarning("Attempt to hard-delete user {UserId} blocked — soft delete only", id);
        return Result.Failure("لا يمكن حذف المستخدمين بشكل نهائي — استخدم خاصية تعطيل الحساب بدلاً من ذلك",
            ErrorCodes.InvalidOperation);
    }

    public Result Reactivate(int id)
    {
        try
        {
            var user = _uow.Users.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (user == null)
                return Result.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

            user.Restore();
            // إعادة التنشيط تفتح الحساب وتصفّر محاولات الدخول الفاشلة (RULE-N37)
            user.Unlock();
            _uow.SaveChanges();

            _logger.LogInformation("User reactivated: {UserName} (ID: {Id})", user.UserName, id);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation reactivating user {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reactivating user {Id}", id);
            return Result.Failure("حدث خطأ أثناء إعادة تنشيط المستخدم");
        }
    }

    public Result<ResetPasswordResponse> ResetPassword(int id)
    {
        try
        {
            var user = _uow.Users.FirstOrDefaultIgnoreFilters(u => u.Id == id);
            if (user == null)
                return Result<ResetPasswordResponse>.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

            string defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword(User.DefaultPassword, workFactor: 12);
            user.ResetPassword(defaultPasswordHash);
            _uow.SaveChanges();

            _logger.LogInformation("Password reset for user {UserName} (Id={UserId}) to default", user.UserName, user.Id);
            _auditLogService.Log(null, "AdminForcePasswordChange", "User", user.Id,
                $"تم إعادة تعيين كلمة المرور للمستخدم {user.UserName} إلى الافتراضية من قبل المسؤول", null);

            return Result<ResetPasswordResponse>.Success(new ResetPasswordResponse(
                user.Id, "أُعيدت كلمة المرور إلى الافتراضية — يجب تغييرها عند أول دخول"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user {Id}", id);
            return Result<ResetPasswordResponse>.Failure("حدث خطأ أثناء إعادة تعيين كلمة المرور.");
        }
    }

    public Result<CurrentUserDto> GetCurrentUser(int id)
    {
        try
        {
            var user = _uow.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return Result<CurrentUserDto>.Failure("المستخدم غير موجود", ErrorCodes.NotFound);

            // Single-admin system: full access across all modules.
            return Result<CurrentUserDto>.Success(new CurrentUserDto(
                Id: user.Id,
                UserName: user.UserName
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user data for {Id}", id);
            return Result<CurrentUserDto>.Failure("حدث خطأ أثناء تحميل بيانات المستخدم.");
        }
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto(
            Id: user.Id,
            UserName: user.UserName,
            MustChangePassword: user.MustChangePassword,
            IsLocked: user.IsLocked,
            IsActive: user.IsActive,
            LastLoginAt: user.LastLoginAt,
            LoginAttempts: user.LoginAttempts,
            DefaultCashBoxId: null,
            CreatedByUserName: user.CreatedByUserName,
            UpdatedByUserName: user.UpdatedByUserName
        );
    }
}
