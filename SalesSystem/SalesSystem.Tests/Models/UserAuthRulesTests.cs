using SalesSystem.Models;

namespace SalesSystem.Tests.Models;

/// <summary>
/// Unit tests for G1 local-desktop User authentication state rules
/// (default password policy, MustChangePassword flow, and 5-attempt lock).
/// </summary>
public class UserAuthRulesTests
{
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
    public void ResetPassword_SetsMustChangePasswordAndClearsAttempts()
    {
        var user = User.CreateWithPassword("cashier", "old-hash", mustChangePassword: false);
        user.RecordLoginAttempt(success: false);
        user.RecordLoginAttempt(success: false);

        user.ResetPassword("default-hash");

        Assert.Equal("default-hash", user.PasswordHash);
        Assert.True(user.MustChangePassword);
        Assert.Equal(0, user.LoginAttempts);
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
    public void RecordLoginAttempt_LocksAccountAfterTwentyFiveFailures()
    {
        var user = User.CreateWithPassword("owner", "hash", mustChangePassword: false);

        for (int i = 0; i < User.MaxFailedAttemptsBeforePermanentLock - 1; i++)
            user.RecordLoginAttempt(success: false);

        Assert.False(user.IsLocked);
        Assert.Equal(User.MaxFailedAttemptsBeforePermanentLock - 1, user.LoginAttempts);

        user.RecordLoginAttempt(success: false);

        Assert.True(user.IsLocked);
        Assert.Equal(User.MaxFailedAttemptsBeforePermanentLock, user.LoginAttempts);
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
