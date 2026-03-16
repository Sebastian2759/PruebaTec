using FluentValidation;

namespace Application.UseCases.User.GetUserById;

public sealed class GetUserByIdValidator : AbstractValidator<GetUserByIdRequest>
{
    public GetUserByIdValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0);
    }
}
