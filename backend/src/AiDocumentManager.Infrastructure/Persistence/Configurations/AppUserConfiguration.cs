using AiDocumentManager.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(user => user.DisplayName).HasMaxLength(AppUser.MaximumDisplayNameLength).IsRequired();
        builder.Property(user => user.CreatedAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
    }
}
