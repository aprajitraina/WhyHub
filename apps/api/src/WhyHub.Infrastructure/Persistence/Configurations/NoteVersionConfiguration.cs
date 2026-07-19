namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Notes;

internal sealed class NoteVersionConfiguration : IEntityTypeConfiguration<NoteVersion>
{
    public void Configure(EntityTypeBuilder<NoteVersion> builder)
    {
        builder.ToTable("note_versions");

        builder.HasKey(version => version.Id);

        builder.Property(version => version.NoteId).HasColumnName("note_id").IsRequired();
        builder.Property(version => version.VersionNumber).HasColumnName("version_number").IsRequired();
        builder.Property(version => version.ContentMarkdown).HasColumnName("content_markdown").IsRequired();
        builder.Property(version => version.EditedBy).HasColumnName("edited_by").IsRequired();
        builder.Property(version => version.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(version => new { version.NoteId, version.VersionNumber }).IsUnique();
    }
}
