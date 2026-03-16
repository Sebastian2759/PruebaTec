using Application.Base;
using MediatR;

namespace Application.UseCases.User.UpdateUser;

public class UpdateUserRequest : IRequest<ResponseBase<UpdateUserResponse>>
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public DateOnly BirthDate { get; init; }
    public string? Phone { get; init; }
    public string CountryCode { get; init; } = default!;
    public bool WantsInformation { get; init; }
}
