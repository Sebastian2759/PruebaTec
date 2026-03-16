using Domain.Base;

namespace Domain.Entities;

public abstract class AuditableEntity : EntityBase
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
