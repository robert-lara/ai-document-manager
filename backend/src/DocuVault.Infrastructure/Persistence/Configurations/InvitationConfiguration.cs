using DocuVault.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuVault.Infrastructure.Persistence.Configurations;

internal sealed class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    private const int MaximumRoleLength = 20;
    private const int TokenHashLength = 64;

    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.ToTable("Invitations");
        builder.HasKey(invitation => invitation.Id);
        builder.Property(invitation => invitation.Id).ValueGeneratedNever();
        builder.Property(invitation => invitation.Email)
            .HasMaxLength(EmailRules.MaximumLength)
            .UseCollation(CollationNames.CaseInsensitive)
            .IsRequired();
        builder.Property(invitation => invitation.Role).HasConversion<string>().HasMaxLength(MaximumRoleLength).IsRequired();
        builder.Property(invitation => invitation.TokenHash).HasMaxLength(TokenHashLength).IsRequired();
        builder.Property(invitation => invitation.CreatedAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
        builder.Property(invitation => invitation.ExpiresAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
        builder.Property(invitation => invitation.AcceptedAtUtc).HasConversion(NullableUtcDateTimeConversion.Instance);
        builder.Property(invitation => invitation.RevokedAtUtc).HasConversion(NullableUtcDateTimeConversion.Instance);
        builder.HasIndex(invitation => invitation.TokenHash).IsUnique();
    }
}
