namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Chat;

internal sealed class MessageReadReceiptConfiguration : IEntityTypeConfiguration<MessageReadReceipt>
{
    public void Configure(EntityTypeBuilder<MessageReadReceipt> builder)
    {
        builder.ToTable("message_read_receipts");

        builder.HasKey(receipt => receipt.Id);

        builder.Property(receipt => receipt.MessageId).HasColumnName("message_id").IsRequired();
        builder.Property(receipt => receipt.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(receipt => receipt.ReadAt).HasColumnName("read_at").IsRequired();

        builder.HasIndex(receipt => new { receipt.MessageId, receipt.UserId }).IsUnique();
        builder.HasIndex(receipt => receipt.UserId);
    }
}
