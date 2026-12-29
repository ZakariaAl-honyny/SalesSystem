namespace SalesSystem.DTO.Responses;

/// <summary>
/// Response returned after admin resets a user's password.
/// The password is reset to the default (SalesSystem.Common.DefaultCredentials.DefaultPassword)
/// and the user must change it on next login.
/// </summary>
public record ResetPasswordResponse(
    int UserId,
    string Message
);
