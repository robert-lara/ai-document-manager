namespace AiDocumentManager.Application.Users.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string Token, string NewPassword);
