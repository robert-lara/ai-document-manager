using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    private const int MaximumActionLength = 30;

    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("AuditEntries");
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        builder.Property(entry => entry.OccurredAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
        builder.Property(entry => entry.Action).HasConversion<string>().HasMaxLength(MaximumActionLength).IsRequired();
        builder.Property(entry => entry.DocumentName).HasMaxLength(ItemNameRules.MaximumLength).IsRequired();
        builder.HasIndex(entry => entry.OccurredAtUtc);
        builder.HasIndex(entry => entry.DocumentId);
    }
}
