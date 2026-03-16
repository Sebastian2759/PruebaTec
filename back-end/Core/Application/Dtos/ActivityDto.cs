namespace Application.Dtos;

public sealed class ActivityDto
{
    public long Id { get; init; }
    public DateTime ActivityDate { get; init; }
    public int UserId { get; init; }
    public string FullName { get; init; } = default!;
    public string ActivityDetail { get; init; } = default!;
}
