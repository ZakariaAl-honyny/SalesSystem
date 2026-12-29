using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة المستخدمين — تعيد بيانات من MockSecurityData.
/// </summary>
public class MockUserDesktopService : IUserDesktopService
{
    // TASK-007 — الختم يأتي من المستخدم الفعّال في الجلسة، تماماً كما يفعل SalesDbContext.
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockUserDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Result<IReadOnlyList<UserDto>> GetAll()
    {
        return Result<IReadOnlyList<UserDto>>.Success(
            MockSecurityData.Users.ToList().AsReadOnly());
    }

    public Result<UserDto> GetById(int id)
    {
        var user = MockSecurityData.Users.FirstOrDefault(u => u.Id == id);
        return user is null
            ? Result<UserDto>.Failure("المستخدم غير موجود")
            : Result<UserDto>.Success(user);
    }

    public Result<UserDto> Create(CreateUserRequest request)
    {
        try
        {
            // 1) اسم المستخدم مطلوب — الرفض الأول قبل أي فحص آخر (RULE-N167).
            if (request is null || string.IsNullOrWhiteSpace(request.UserName))
                return Result<UserDto>.Failure("اسم المستخدم مطلوب");

            var userName = request.UserName.Trim();

            // 2) التحقق من عدم تكرار اسم المستخدم
            if (MockSecurityData.Users.Any(u => u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase)))
                return Result<UserDto>.Failure("اسم المستخدم موجود مسبقاً");

            var nextId = MockSecurityData.Users.Max(u => u.Id) + 1;

            var user = new UserDto(
                Id: nextId,
                UserName: userName,
                MustChangePassword: true,
                IsLocked: false,
                IsActive: true,
                LastLoginAt: null,
                LoginAttempts: 0,
                DefaultCashBoxId: request.DefaultCashBoxId,
                CreatedByUserName: _currentUser.UserName);

            MockSecurityData.Users.Add(user);

            // 3) الإنشاء يخزّن كلمة المرور الافتراضية من البيت الواحد دائماً (TASK-094 — لا كلمة مرور في الطلب).
            MockSecurityData.SetPassword(user.Id, MockSecurityData.DefaultPassword);

            return Result<UserDto>.Success(user);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "MockUserDesktopService.Create failed for user {UserName}", request?.UserName);
            return Result<UserDto>.Failure("حدث خطأ غير متوقع أثناء إضافة المستخدم.");
        }
    }

    public Result<UserDto> Update(int id, UpdateUserRequest request)
    {
        try
        {
            var existing = MockSecurityData.Users.FirstOrDefault(u => u.Id == id);
            if (existing is null)
                return Result<UserDto>.Failure("المستخدم غير موجود");

            var updated = existing with
            {
                IsLocked = request.IsLocked ?? existing.IsLocked,
                IsActive = request.IsActive ?? existing.IsActive,
                UpdatedByUserName = _currentUser.UserName
            };

            MockSecurityData.ReplaceUser(existing, updated);

            // التعديل لا يغيّر كلمة المرور إطلاقاً (TASK-094 — التغيير من شاشة تغيير كلمة المرور أو إعادة التعيين).

            return Result<UserDto>.Success(updated);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "MockUserDesktopService.Update failed for userId {UserId}", id);
            return Result<UserDto>.Failure("حدث خطأ غير متوقع أثناء تعديل المستخدم.");
        }
    }

    public Result Delete(int id)
    {
        try
        {
            var existing = MockSecurityData.Users.FirstOrDefault(u => u.Id == id);
            if (existing is null)
                return Result.Failure("المستخدم غير موجود");

            // لا يمكن حذف مدير النظام (المستخدم الجذري)
            if (existing.UserName.Equals("admin", StringComparison.OrdinalIgnoreCase))
                return Result.Failure("لا يمكن حذف حساب مدير النظام.");

            MockSecurityData.ReplaceUser(existing, existing with { IsActive = false });

            // التعطيل (SoftDelete) لا يمسّ كلمة المرور المخزَّنة — نفس سلوك UserService.Delete.
            return Result.Success();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "MockUserDesktopService.Delete failed for userId {UserId}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء تعطيل المستخدم.");
        }
    }

    public Result Reactivate(int id)
    {
        try
        {
            var existing = MockSecurityData.Users.FirstOrDefault(u => u.Id == id);
            if (existing is null)
                return Result.Failure("المستخدم غير موجود");

            // إعادة التنشيط تُرجع الحساب نشطاً وتفتح القفل وتصفّر محاولات الدخول مع إبقاء كلمة المرور
            // — نفس UserService.Reactivate (Restore + Unlock).
            MockSecurityData.ReplaceUser(existing,
                existing with { IsActive = true, IsLocked = false, LoginAttempts = 0 });

            return Result.Success();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "MockUserDesktopService.Reactivate failed for userId {UserId}", id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إعادة تنشيط المستخدم.");
        }
    }

    public Result<ResetPasswordResponse> ResetPassword(int id)
    {
        try
        {
            var existing = MockSecurityData.Users.FirstOrDefault(u => u.Id == id);
            if (existing is null)
                return Result<ResetPasswordResponse>.Failure("المستخدم غير موجود");

            // إعادة التعيين تكتب الكلمة الافتراضية من البيت الواحد في المخزن نفسه (لا رسالة بلا أثر)
            // وتفتح الحساب وتلزم التغيير عند أول دخول — وتعيد الكلمة المخزَّنة فعلاً.
            var password = MockSecurityData.SetPassword(existing.Id, MockSecurityData.DefaultPassword);

            MockSecurityData.ReplaceUser(existing,
                existing with { MustChangePassword = true, IsLocked = false, LoginAttempts = 0 });

            var response = new ResetPasswordResponse(
                UserId: id,
                Message: $"تم إعادة تعيين كلمة المرور إلى الافتراضية ({password}). يجب على المستخدم تغييرها عند تسجيل الدخول التالي.");

            return Result<ResetPasswordResponse>.Success(response);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "MockUserDesktopService.ResetPassword failed for userId {UserId}", id);
            return Result<ResetPasswordResponse>.Failure("حدث خطأ غير متوقع أثناء إعادة تعيين كلمة المرور.");
        }
    }
}
