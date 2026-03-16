using Application.Base;
using MediatR;

namespace Application.UseCases.User.GetUsers;

public class GetUsersRequest : IRequest<ResponseBase<GetUsersResponse>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Name { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? CountryCode { get; init; }
    public bool? WantsInformation { get; init; }
    public bool IncludeDeleted { get; init; } = false;
    public string SortColumn { get; init; } = "CreatedAt";
    public string SortDirection { get; init; } = "DESC";
}
