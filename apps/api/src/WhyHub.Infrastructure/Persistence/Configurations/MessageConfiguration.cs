namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Chat;

internal sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(message => message.Id);

        builder.Property(message => message.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(message => message.SenderId).HasColumnName("sender_id").IsRequired();
        builder.Property(message => message.Content)
            .HasColumnName("content")
            .HasMaxLength(Message.MaxContentLength)
            .IsRequired();
        builder.Property(message => message.AttachmentFileId).HasColumnName("attachment_file_id");
        builder.Property(message => message.EditedAt).HasColumnName("edited_at");
        builder.Property(message => message.DeletedAt).HasColumnName("deleted_at");
        builder.Property(message => message.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(message => new { message.SpaceId, message.CreatedAt });
        builder.HasIndex(message => message.SenderId);
    }
}
