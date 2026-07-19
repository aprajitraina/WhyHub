namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Notes;

internal sealed class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("notes");

        builder.HasKey(note => note.Id);

        builder.Property(note => note.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(note => note.AuthorId).HasColumnName("author_id").IsRequired();
        builder.Property(note => note.Title)
            .HasColumnName("title")
            .HasMaxLength(Note.MaxTitleLength)
            .IsRequired();
        builder.Property(note => note.ContentMarkdown).HasColumnName("content_markdown").IsRequired();
        builder.Property(note => note.CurrentVersion).HasColumnName("current_version").IsRequired();
        builder.Property(note => note.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(note => note.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(note => note.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(note => new { note.SpaceId, note.UpdatedAt });
        builder.HasIndex(note => note.AuthorId);
    }
}
