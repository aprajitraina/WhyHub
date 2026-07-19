namespace WhyHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Email)
            .HasColumnName("email")
            .HasMaxLength(User.MaxEmailLength)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasFilter("deleted_at IS NULL");

        builder.Property(user => user.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(user => user.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(User.MaxDisplayNameLength)
            .IsRequired();

        builder.Property(user => user.Bio)
            .HasColumnName("bio")
            .HasMaxLength(User.MaxBioLength);

        builder.Property(user => user.AvatarObjectKey)
            .HasColumnName("avatar_object_key")
            .HasMaxLength(512);

        builder.Property(user => user.TimeZoneId)
            .HasColumnName("time_zone_id")
            .HasMaxLength(User.MaxTimeZoneIdLength)
            .HasDefaultValue(User.DefaultTimeZoneId)
            .IsRequired();

        builder.Property(user => user.Locale)
            .HasColumnName("locale")
            .HasMaxLength(User.MaxLocaleLength)
            .HasDefaultValue(User.DefaultLocale)
            .IsRequired();

        builder.Property(user => user.EmailVerified)
            .HasColumnName("email_verified")
            .IsRequired();

        builder.Property(user => user.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(user => user.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.Property(user => user.DeletedAt)
            .HasColumnName("deleted_at");

        builder.HasQueryFilter(user => user.DeletedAt == null);
    }
}
