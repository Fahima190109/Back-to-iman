namespace ReturnToIman.Domain.Common;

/// <summary>
/// Base type for every aggregate/entity. Audit fields are set by the persistence layer.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
