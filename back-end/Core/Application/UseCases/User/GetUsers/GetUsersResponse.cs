using Application.Common;

namespace Application.UseCases.User.GetUsers;

public sealed class GetUsersResponse
{
    public required PagedResult<GetUsersItemResponse> Users { get; init; }
}

public sealed class GetUsersItemResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public DateOnly BirthDate { get; init; }
    public string? Phone { get; init; }
    public string CountryCode { get; init; } = default!;
    public bool WantsInformation { get; init; }
    public bool IsDeleted { get; init; }
    public DateTime CreatedAt { get; init; }
}
