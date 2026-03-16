using FluentValidation;

namespace Application.UseCases.User.UpdateUser;

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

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
