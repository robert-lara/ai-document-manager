using DocuVault.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuVault.Infrastructure.Persistence.Configurations;

internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    private const int MaximumRoleLength = 20;
    private const int MaximumPasswordHashLength = 512;

    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).ValueGeneratedNever();
        builder.Property(user => user.Email)
            .HasMaxLength(EmailRules.MaximumLength)
            .UseCollation(CollationNames.CaseInsensitive)
            .IsRequired();
        builder.Property(user => user.DisplayName).HasMaxLength(AppUser.MaximumDisplayNameLength).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(MaximumPasswordHashLength).IsRequired();
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(MaximumRoleLength).IsRequired();
        builder.Property(user => user.CreatedAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
        builder.Ignore(user => user.IsAdmin);
        builder.HasIndex(user => user.Email).IsUnique();
    }
}
