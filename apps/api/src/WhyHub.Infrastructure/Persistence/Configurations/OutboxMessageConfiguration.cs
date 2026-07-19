namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Audit;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Type)
            .HasColumnName("type")
            .HasMaxLength(OutboxMessage.MaxTypeLength)
            .IsRequired();
        builder.Property(item => item.PayloadJson)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(item => item.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(item => item.ProcessedAt).HasColumnName("processed_at");
        builder.Property(item => item.RetryCount).HasColumnName("retry_count").IsRequired();

        builder.HasIndex(item => item.ProcessedAt)
            .HasFilter("processed_at IS NULL");
    }
}
