namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Files;

internal sealed class FileItemConfiguration : IEntityTypeConfiguration<FileItem>
{
    public void Configure(EntityTypeBuilder<FileItem> builder)
    {
        builder.ToTable("file_items");

        builder.HasKey(file => file.Id);

        builder.Property(file => file.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(file => file.FolderId).HasColumnName("folder_id");
        builder.Property(file => file.UploadedBy).HasColumnName("uploaded_by").IsRequired();
        builder.Property(file => file.Name)
            .HasColumnName("name")
            .HasMaxLength(FileItem.MaxNameLength)
            .IsRequired();
        builder.Property(file => file.ContentType).HasColumnName("content_type").HasMaxLength(128).IsRequired();
        builder.Property(file => file.SizeBytes).HasColumnName("size_bytes").IsRequired();
        builder.Property(file => file.StorageKey).HasColumnName("storage_key").HasMaxLength(512).IsRequired();
        builder.Property(file => file.EncryptionKeyId).HasColumnName("encryption_key_id").HasMaxLength(64).IsRequired();
        builder.Property(file => file.ContentHash).HasColumnName("content_hash").HasMaxLength(128).IsRequired();
        builder.Property(file => file.CurrentVersion).HasColumnName("current_version").IsRequired();
        builder.Property(file => file.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(file => file.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(file => new { file.SpaceId, file.FolderId, file.Name })
            .IsUnique()
            .HasFilter("deleted_at IS NULL");
        builder.HasIndex(file => file.UploadedBy);
    }
}
