namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Files;

internal sealed class FolderConfiguration : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("folders");

        builder.HasKey(folder => folder.Id);

        builder.Property(folder => folder.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(folder => folder.ParentFolderId).HasColumnName("parent_folder_id");
        builder.Property(folder => folder.Name)
            .HasColumnName("name")
            .HasMaxLength(Folder.MaxNameLength)
            .IsRequired();
        builder.Property(folder => folder.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(folder => folder.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(folder => new { folder.SpaceId, folder.ParentFolderId, folder.Name })
            .IsUnique()
            .HasFilter("deleted_at IS NULL");
    }
}
