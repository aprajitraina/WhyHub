namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Users;

internal sealed class UserActivityEventConfiguration : IEntityTypeConfiguration<UserActivityEvent>
{
    public void Configure(EntityTypeBuilder<UserActivityEvent> builder)
    {
        builder.ToTable("user_activity_events");

        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(activity => activity.EventType)
            .HasColumnName("event_type")
            .HasMaxLength(UserActivityEvent.MaxEventTypeLength)
            .IsRequired();

        builder.Property(activity => activity.Description)
            .HasColumnName("description")
            .HasMaxLength(UserActivityEvent.MaxDescriptionLength)
            .IsRequired();

        builder.Property(activity => activity.OccurredAt)
            .HasColumnName("occurred_at")
            .IsRequired();

        builder.HasIndex(activity => new { activity.UserId, activity.OccurredAt });
    }
}
