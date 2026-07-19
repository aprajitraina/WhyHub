namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Audit;

internal sealed class ChainTransactionConfiguration : IEntityTypeConfiguration<ChainTransaction>
{
    public void Configure(EntityTypeBuilder<ChainTransaction> builder)
    {
        builder.ToTable("chain_transactions");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.ChainTxId)
            .HasColumnName("chain_tx_id")
            .HasMaxLength(ChainTransaction.MaxReferenceLength)
            .IsRequired();
        builder.Property(item => item.BlockHash)
            .HasColumnName("block_hash")
            .HasMaxLength(ChainTransaction.MaxReferenceLength)
            .IsRequired();
        builder.Property(item => item.ContentHash)
            .HasColumnName("content_hash")
            .HasMaxLength(ChainTransaction.MaxReferenceLength)
            .IsRequired();
        builder.Property(item => item.Signature)
            .HasColumnName("signature")
            .HasMaxLength(ChainTransaction.MaxSignatureLength)
            .IsRequired();
        builder.Property(item => item.AnchoredAt).HasColumnName("anchored_at").IsRequired();

        builder.HasIndex(item => item.ChainTxId).IsUnique();
        builder.HasIndex(item => item.ContentHash);
    }
}
