using DocuVault.Domain.Documents;
using DocuVault.Domain.Folders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocuVault.Infrastructure.Persistence.Configurations;

internal sealed class FolderConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("Folders");
        builder.HasKey(folder => folder.Id);
        builder.Property(folder => folder.Id).ValueGeneratedNever();
        builder.Property(folder => folder.Name)
            .HasMaxLength(ItemNameRules.MaximumLength)
            .UseCollation(CollationNames.CaseInsensitive)
            .IsRequired();
        builder.Property(folder => folder.CreatedAtUtc)
            .HasConversion(UtcDateTimeConversion.Instance)
            .IsRequired();
        builder.HasIndex(folder => folder.ParentFolderId);
        builder.HasIndex(folder => folder.OwnerId);
        builder.HasOne<Folder>()
            .WithMany()
            .HasForeignKey(folder => folder.ParentFolderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
