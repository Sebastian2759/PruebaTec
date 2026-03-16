namespace Domain.Entities;

public sealed class UserEntity : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateOnly BirthDate { get; set; }
    public string? Phone { get; set; }
    public string CountryCode { get; set; } = default!;
    public bool WantsInformation { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public ICollection<ActivityEntity> Activities { get; set; } = new List<ActivityEntity>();
}
