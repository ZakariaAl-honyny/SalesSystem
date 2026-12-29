using SalesSystem.Common;
using SalesSystem.Models;

namespace SalesSystem.Tests.Models;

/// <summary>
/// Unit tests for G1 local-desktop User authentication state rules
/// (default password policy, MustChangePassword flow, and 5-attempt lock).
/// </summary>
public class UserAuthRulesTests
{
    [Fact]
    public void DefaultPassword_IsTheUnifiedSharedConstant()
    {
        Assert.Equal("111", DefaultCredentials.DefaultPassword);
        Assert.Equal(DefaultCredentials.DefaultPassword, User.DefaultPassword);
    }

    [Fact]
    public void CreateWithPassword_WhenMustChangePasswordTrue_SetsExpectedState()
    {
        var user = User.CreateWithPassword("shopowner", "hash-1", mustChangePassword: true);

        Assert.Equal("shopowner", user.UserName);
        Assert.True(user.MustChangePassword);
        Assert.False(user.IsLocked);
        Assert.Equal(0, user.LoginAttempts);
    }

    [Fact]
    public void ResetPassword_SetsMustChangePasswordClearsAttemptsAndUnlocks()
    {
        var user = User.CreateWithPassword("cashier", "old-hash", mustChangePassword: false);
        for (int i = 0; i < User.MaxFailedAttemptsBeforePermanentLock; i++)
            user.RecordLoginAttempt(success: false);
        Assert.True(user.IsLocked);

        user.ResetPassword("default-hash");

        Assert.Equal("default-hash", user.PasswordHash);
        Assert.True(user.MustChangePassword);
        Assert.Equal(0, user.LoginAttempts);
        Assert.False(user.IsLocked);
    }

    [Fact]
    public void ChangePassword_ClearsMustChangePasswordAndAttempts()
    {
        var user = User.CreateWithPassword("owner", "default-hash", mustChangePassword: true);
        user.RecordLoginAttempt(success: false);

        user.ChangePassword("new-hash");

        Assert.Equal("new-hash", user.PasswordHash);
        Assert.False(user.MustChangePassword);
        Assert.Equal(0, user.LoginAttempts);
    }

    [Fact]
    public void RecordLoginAttempt_LocksAccountAfterFiveFailures()
    {
        Assert.Equal(5, User.MaxFailedAttemptsBeforePermanentLock);

        var user = User.CreateWithPassword("owner", "hash", mustChangePassword: false);

        for (int i = 0; i < 4; i++)
            user.RecordLoginAttempt(success: false);

        Assert.False(user.IsLocked);
        Assert.Equal(4, user.LoginAttempts);

        user.RecordLoginAttempt(success: false);

        Assert.True(user.IsLocked);
        Assert.Equal(5, user.LoginAttempts);
    }

    [Fact]
    public void RecordLoginAttempt_OnSuccess_ResetsAttemptsAndUnlocks()
    {
        var user = User.CreateWithPassword("owner", "hash", mustChangePassword: false);
        user.RecordLoginAttempt(success: false);
        user.RecordLoginAttempt(success: false);

        user.RecordLoginAttempt(success: true);

        Assert.False(user.IsLocked);
        Assert.Equal(0, user.LoginAttempts);
        Assert.NotNull(user.LastLoginAt);
    }
}
