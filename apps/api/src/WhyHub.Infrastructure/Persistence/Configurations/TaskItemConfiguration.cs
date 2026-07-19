namespace WhyHub.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhyHub.Domain.Tasks;

internal sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.SpaceId).HasColumnName("space_id").IsRequired();
        builder.Property(task => task.Title)
            .HasColumnName("title")
            .HasMaxLength(TaskItem.MaxTitleLength)
            .IsRequired();
        builder.Property(task => task.Description).HasColumnName("description");
        builder.Property(task => task.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(task => task.Priority)
            .HasColumnName("priority")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(task => task.AssigneeId).HasColumnName("assignee_id");
        builder.Property(task => task.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(task => task.DueDate).HasColumnName("due_date");
        builder.Property(task => task.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(task => task.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(task => task.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(task => task.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(task => new { task.SpaceId, task.Status, task.SortOrder });
        builder.HasIndex(task => task.AssigneeId);
        builder.HasIndex(task => task.CreatedBy);
    }
}
