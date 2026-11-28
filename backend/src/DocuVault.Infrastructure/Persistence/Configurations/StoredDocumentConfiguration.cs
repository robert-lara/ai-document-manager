using DocuVault.Domain.Documents;
using DocuVault.Domain.Folders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuVault.Infrastructure.Persistence.Configurations;

internal sealed class StoredDocumentConfiguration : IEntityTypeConfiguration<StoredDocument>
{
    private const int MaximumKindLength = 20;
    private const int MaximumStorageKeyLength = 64;

    public void Configure(EntityTypeBuilder<StoredDocument> builder)
    {
        builder.ToTable("Documents");
        builder.HasKey(document => document.Id);
        builder.Property(document => document.Id).ValueGeneratedNever();
        builder.Property(document => document.Name)
            .HasMaxLength(ItemNameRules.MaximumLength)
            .UseCollation(CollationNames.CaseInsensitive)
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
        builder.HasIndex(document => document.FolderId);
        builder.HasIndex(document => document.OwnerId);
        builder.HasOne<Folder>()
            .WithMany()
            .HasForeignKey(document => document.FolderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
