namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Spaces;

internal sealed class SpaceConfiguration : IEntityTypeConfiguration<Space>
{
    public void Configure(EntityTypeBuilder<Space> builder)
    {
        builder.ToTable("spaces");

        builder.HasKey(space => space.Id);

        builder.Property(space => space.OwnerId).HasColumnName("owner_id").IsRequired();
        builder.Property(space => space.Name).HasColumnName("name").HasMaxLength(Space.MaxNameLength).IsRequired();
        builder.Property(space => space.Description).HasColumnName("description").HasMaxLength(Space.MaxDescriptionLength);
        builder.Property(space => space.Slug).HasColumnName("slug").HasMaxLength(Space.MaxSlugLength).IsRequired();

        builder.HasIndex(space => space.Slug)
            .IsUnique()
            .HasFilter("deleted_at IS NULL");

        builder.Property(space => space.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(space => space.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(space => space.DeletedAt).HasColumnName("deleted_at");

        builder.HasQueryFilter(space => space.DeletedAt == null);
    }
}
