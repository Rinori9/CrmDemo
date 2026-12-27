namespace CRM.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>Raised when an operation would break a business invariant.</summary>
public sealed class DomainException(string message) : Exception(message);
