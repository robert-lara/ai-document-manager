using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Folders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class StoredDocumentConfiguration : IEntityTypeConfiguration<StoredDocument>
{
    private const int MaximumKindLength = 20;
    private const int MaximumStorageKeyLength = 64;
    private const int MaximumProcessingStateLength = 20;

    public void Configure(EntityTypeBuilder<StoredDocument> builder)
    {
        builder.ToTable("Documents");
        builder.HasKey(document => document.Id);
        builder.Property(document => document.Id).ValueGeneratedNever();
        builder.Property(document => document.Name)
            .HasMaxLength(ItemNameRules.MaximumLength)
            .IsRequired();
        builder.Property(document => document.Kind)
            .HasConversion<string>()
            .HasMaxLength(MaximumKindLength)
            .IsRequired();
        builder.Property(document => document.StorageKey)
            .HasMaxLength(MaximumStorageKeyLength)
            .IsRequired();
        builder.Property(document => document.ExtractedText).IsRequired();
        builder.Property(document => document.Summary)
            .HasMaxLength(StoredDocument.MaximumSummaryLength)
            .IsRequired();
        builder.Property(document => document.SizeInBytes).IsRequired();
        builder.Property(document => document.UploadedAtUtc)
            .HasConversion(UtcDateTimeConversion.Instance)
            .IsRequired();
        builder.Property(document => document.ProcessingState)
            .HasConversion<string>()
            .HasMaxLength(MaximumProcessingStateLength)
            .IsRequired();
        builder.Property(document => document.FileWithAssistant).IsRequired();
        builder.HasIndex(document => document.UploadedAtUtc)
            .HasFilter("[ProcessingState] = 'Processing'")
            .HasDatabaseName("IX_Documents_Processing");
        builder.HasIndex(document => document.FolderId);
        builder.HasIndex(document => new { document.OwnerId, document.FolderId, document.Name, document.Id });
        builder.HasIndex(document => new { document.Name, document.Id });
        builder.HasOne<Folder>()
            .WithMany()
            .HasForeignKey(document => document.FolderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
