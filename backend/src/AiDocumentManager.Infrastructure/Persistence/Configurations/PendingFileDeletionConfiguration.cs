using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class PendingFileDeletionConfiguration : IEntityTypeConfiguration<PendingFileDeletion>
{
    private const int MaximumStorageKeyLength = 64;

    public void Configure(EntityTypeBuilder<PendingFileDeletion> builder)
    {
        builder.ToTable("PendingFileDeletions");
        builder.HasKey(deletion => deletion.Id);
        builder.Property(deletion => deletion.StorageKey).HasMaxLength(MaximumStorageKeyLength).IsRequired();
        builder.Property(deletion => deletion.QueuedAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
    }
}
