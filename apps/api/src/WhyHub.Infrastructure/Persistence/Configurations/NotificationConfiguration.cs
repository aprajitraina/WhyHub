namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Notifications;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");

        builder.HasKey(notification => notification.Id);

        builder.Property(notification => notification.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(notification => notification.Type)
            .HasColumnName("type")
            .HasMaxLength(Notification.MaxTypeLength)
            .IsRequired();
        builder.Property(notification => notification.Title)
            .HasColumnName("title")
            .HasMaxLength(Notification.MaxTitleLength)
            .IsRequired();
        builder.Property(notification => notification.Message)
            .HasColumnName("message")
            .HasMaxLength(Notification.MaxMessageLength)
            .IsRequired();
        builder.Property(notification => notification.ActionUrl)
            .HasColumnName("action_url")
            .HasMaxLength(Notification.MaxActionUrlLength);
        builder.Property(notification => notification.SpaceId).HasColumnName("space_id");
        builder.Property(notification => notification.ResourceType)
            .HasColumnName("resource_type")
            .HasMaxLength(Notification.MaxResourceTypeLength);
        builder.Property(notification => notification.ResourceId).HasColumnName("resource_id");
        builder.Property(notification => notification.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(notification => notification.ReadAt).HasColumnName("read_at");

        builder.HasIndex(notification => new { notification.UserId, notification.CreatedAt });
        builder.HasIndex(notification => new { notification.UserId, notification.ReadAt });
    }
}
