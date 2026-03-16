using Domain.Base;

namespace Domain.Entities;

public sealed class ActivityEntity : EntityBase
{
    public long Id { get; set; }
    public DateTime CreateDate { get; set; }
    public int UserId { get; set; }
    public string Activity { get; set; } = default!;

    public UserEntity User { get; set; } = default!;
}
