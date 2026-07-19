namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Spaces;

internal sealed class SpaceMemberConfiguration : IEntityTypeConfiguration<SpaceMember>
{
    public void Configure(EntityTypeBuilder<SpaceMember> builder)
    {
        builder.ToTable("space_members");

        builder.HasKey(member => member.Id);

        builder.Property(member => member.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(member => member.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(member => member.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(member => member.JoinedAt).HasColumnName("joined_at").IsRequired();
        builder.Property(member => member.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(member => new { member.SpaceId, member.UserId }).IsUnique();
        builder.HasIndex(member => member.UserId);
    }
}
