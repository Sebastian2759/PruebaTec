namespace Application.UseCases.User.GetUserById;

public sealed class GetUserByIdResponse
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
    public DateTime? UpdatedAt { get; init; }
    public DateTime? DeletedAt { get; init; }
}