namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Audit;

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("audit_events");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(item => item.ActorId).HasColumnName("actor_id").IsRequired();
        builder.Property(item => item.Action)
            .HasColumnName("action")
            .HasMaxLength(AuditEvent.MaxActionLength)
            .IsRequired();
        builder.Property(item => item.ResourceType)
            .HasColumnName("resource_type")
            .HasMaxLength(AuditEvent.MaxResourceTypeLength)
            .IsRequired();
        builder.Property(item => item.ResourceId).HasColumnName("resource_id").IsRequired();
        builder.Property(item => item.ContentHash)
            .HasColumnName("content_hash")
            .HasMaxLength(AuditEvent.MaxContentHashLength)
            .IsRequired();
        builder.Property(item => item.ChainTxId)
            .HasColumnName("chain_tx_id")
            .HasMaxLength(AuditEvent.MaxChainReferenceLength);
        builder.Property(item => item.ChainBlockHash)
            .HasColumnName("chain_block_hash")
            .HasMaxLength(AuditEvent.MaxChainReferenceLength);
        builder.Property(item => item.MetadataJson)
            .HasColumnName("metadata")
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(item => item.OccurredAt).HasColumnName("occurred_at").IsRequired();

        builder.HasIndex(item => new { item.SpaceId, item.OccurredAt });
        builder.HasIndex(item => item.ContentHash);
    }
}
