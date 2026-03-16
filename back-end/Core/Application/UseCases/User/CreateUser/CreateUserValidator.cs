using FluentValidation;

namespace Application.UseCases.User.CreateUser;

public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100)
            .Matches(@"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$");

        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress();

        RuleFor(x => x.BirthDate)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));

        RuleFor(x => x.Phone)
            .Matches(@"^\d+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.CountryCode)
            .NotEmpty()
            .Length(3)
            .Matches(@"^[A-Z]{3}$");
    }
}
