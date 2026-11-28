using DocuVault.Domain.Users;

namespace DocuVault.Api.Tests;

public sealed class RulesTests
{
    [Theory]
    [InlineData("person@example.com", true)]
    [InlineData("  Person@Example.COM ", true)]
    [InlineData("no-at-sign", false)]
    [InlineData("", false)]
    [InlineData("two@@example.com", false)]
    public void Email_addresses_are_validated(string email, bool valid)
    {
        Assert.Equal(valid, EmailRules.FindViolations(email).Count == 0);
    }

    [Fact]
    public void Email_addresses_are_normalised_to_lower_case()
    {
        Assert.Equal("person@example.com", EmailRules.Normalize("  Person@Example.COM "));
    }

    [Theory]
    [InlineData("short", false)]
    [InlineData("exactly12char", true)]
    [InlineData("            ", false)]
    public void Passwords_need_enough_length(string password, bool valid)
    {
        Assert.Equal(valid, PasswordRules.FindViolations(password).Count == 0);
    }

    [Fact]
    public void Invitations_expire()
    {
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var invitation = Invitation.Create("a@example.com", UserRole.User, "hash", Guid.NewGuid(), created, TimeSpan.FromDays(7));

        Assert.True(invitation.IsUsable(created.AddDays(6)));
        Assert.False(invitation.IsUsable(created.AddDays(8)));
    }

    [Fact]
    public void Used_or_revoked_invitations_cannot_be_used_again()
    {
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var accepted = Invitation.Create("a@example.com", UserRole.User, "hash", Guid.NewGuid(), created, TimeSpan.FromDays(7));
        var revoked = Invitation.Create("b@example.com", UserRole.User, "hash2", Guid.NewGuid(), created, TimeSpan.FromDays(7));

        accepted.MarkAccepted(created);
        revoked.Revoke(created);

        Assert.False(accepted.IsUsable(created));
        Assert.False(revoked.IsUsable(created));
    }
}
