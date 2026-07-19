namespace WhyHub.SharedKernel.Entities;

/// <summary>
/// Base type for entities with audit timestamps and optional soft delete.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAt { get; protected set; }

    public DateTimeOffset UpdatedAt { get; protected set; }

    public DateTimeOffset? DeletedAt { get; protected set; }

    protected AuditableEntity(Guid id)
        : base(id)
    {
    }

    protected AuditableEntity()
    {
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public void MarkDeleted(DateTimeOffset deletedAt) => DeletedAt = deletedAt;

    internal void SetCreated(DateTimeOffset utcNow)
    {
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    internal void SetUpdated(DateTimeOffset utcNow) => UpdatedAt = utcNow;
}
