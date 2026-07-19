namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Files;

internal sealed class FileVersionConfiguration : IEntityTypeConfiguration<FileVersion>
{
    public void Configure(EntityTypeBuilder<FileVersion> builder)
    {
        builder.ToTable("file_versions");

        builder.HasKey(version => version.Id);

        builder.Property(version => version.FileItemId).HasColumnName("file_item_id").IsRequired();
        builder.Property(version => version.VersionNumber).HasColumnName("version_number").IsRequired();
        builder.Property(version => version.StorageKey).HasColumnName("storage_key").HasMaxLength(512).IsRequired();
        builder.Property(version => version.ContentHash).HasColumnName("content_hash").HasMaxLength(128).IsRequired();
        builder.Property(version => version.SizeBytes).HasColumnName("size_bytes").IsRequired();
        builder.Property(version => version.UploadedBy).HasColumnName("uploaded_by").IsRequired();
        builder.Property(version => version.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(version => new { version.FileItemId, version.VersionNumber }).IsUnique();
    }
}
