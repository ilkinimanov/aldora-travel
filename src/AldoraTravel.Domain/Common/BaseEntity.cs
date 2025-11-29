namespace AldoraTravel.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; }

    public void SetCreated()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetUpdated()
    {
        CreatedAt = DateTime.UtcNow;
    }
}
