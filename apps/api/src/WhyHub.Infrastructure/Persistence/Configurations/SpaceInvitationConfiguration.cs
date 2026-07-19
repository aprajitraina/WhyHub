namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Spaces;

internal sealed class SpaceInvitationConfiguration : IEntityTypeConfiguration<SpaceInvitation>
{
    public void Configure(EntityTypeBuilder<SpaceInvitation> builder)
    {
        builder.ToTable("space_invitations");

        builder.HasKey(invitation => invitation.Id);

        builder.Property(invitation => invitation.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(invitation => invitation.InvitedByUserId).HasColumnName("invited_by").IsRequired();
        builder.Property(invitation => invitation.Email).HasColumnName("email").HasMaxLength(256).IsRequired();
        builder.Property(invitation => invitation.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(invitation => invitation.TokenHash).HasColumnName("token_hash").HasMaxLength(128).IsRequired();
        builder.HasIndex(invitation => invitation.TokenHash).IsUnique();
        builder.Property(invitation => invitation.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(invitation => invitation.ExpiresAt).HasColumnName("expires_at").IsRequired();
        builder.Property(invitation => invitation.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(invitation => new { invitation.SpaceId, invitation.Email });
    }
}
