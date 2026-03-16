using Application.Base;
using MediatR;

namespace Application.UseCases.Activities.GetActivities;

public sealed class GetActivitiesRequest : IRequest<ResponseBase<GetActivitiesResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int? UserId { get; init; }
    public string? FullName { get; init; }
    public string? Activity { get; init; }
    public DateTime? DateFrom { get; init; }
    public DateTime? DateTo { get; init; }
    public string SortColumn { get; init; } = "CreateDate";
    public string SortDirection { get; init; } = "DESC";
}
