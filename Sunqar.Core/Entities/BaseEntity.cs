using Sunqar.Core.Entities.Interfaces;

namespace Sunqar.Core.Entities;

public abstract class BaseEntity : ISoftDeletable
{
    protected BaseEntity()
    {
        Id = Guid.NewGuid(); // ID генерируется при создании объекта
    }

    public Guid Id { get; protected set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    // Реализация интерфейса ISoftDeletable
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
}