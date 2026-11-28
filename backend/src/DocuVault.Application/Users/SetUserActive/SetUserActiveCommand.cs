namespace DocuVault.Application.Users.SetUserActive;

public sealed record SetUserActiveCommand(Guid UserId, bool IsActive);
