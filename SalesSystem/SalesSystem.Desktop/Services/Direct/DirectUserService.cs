using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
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
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectUserService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.GetAllAsync(includeInactive: true, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.GetAllAsync failed");
            return Result<IReadOnlyList<UserDto>>.Failure("حدث خطأ أثناء جلب قائمة المستخدمين");
        }
    }

    public async Task<Result<UserDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.GetByIdAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.GetByIdAsync failed for id {Id}", id);
            return Result<UserDto>.Failure("حدث خطأ أثناء جلب بيانات المستخدم");
        }
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.CreateAsync(request, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.CreateAsync failed");
            return Result<UserDto>.Failure("حدث خطأ أثناء إنشاء المستخدم");
        }
    }

    public async Task<Result<UserDto>> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.UpdateAsync(id, request, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.UpdateAsync failed for id {Id}", id);
            return Result<UserDto>.Failure("حدث خطأ أثناء تحديث بيانات المستخدم");
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.DeleteAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.DeleteAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ أثناء حذف المستخدم");
        }
    }

    public async Task<Result<ResetPasswordResponse>> ResetPasswordAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.ResetPasswordAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.ResetPasswordAsync failed for id {Id}", id);
            return Result<ResetPasswordResponse>.Failure("حدث خطأ أثناء إعادة تعيين كلمة المرور");
        }
    }

    public async Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var users = sp.GetRequiredService<BizInterfaces.IUserService>();
                return await users.ReactivateAsync(id, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectUserService.ReactivateAsync failed for id {Id}", id);
            return Result.Failure("حدث خطأ أثناء إعادة تنشيط المستخدم");
        }
    }
}
