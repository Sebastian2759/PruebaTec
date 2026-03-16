using FluentValidation;

namespace Application.UseCases.User.DeleteUser;

public sealed class DeleteUserValidator : AbstractValidator<DeleteUserRequest>
{
    public DeleteUserValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0);
    }
}