using Application.Common;

namespace Application.UseCases.Activities.GetActivities;

public sealed class GetActivitiesResponse
{
    public required PagedResult<GetActivitiesItemResponse> Activities { get; init; }
}

public sealed class GetActivitiesItemResponse
{
    public long Id { get; init; }
    public DateTime ActivityDate { get; init; }
    public int UserId { get; init; }
    public string FullName { get; init; } = default!;
    public string ActivityDetail { get; init; } = default!;
}
