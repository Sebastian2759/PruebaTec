
using Application.Base;
using MediatR;

namespace Application.UseCases.User.DeleteUser;

public sealed class DeleteUserRequest : IRequest<ResponseBase<DeleteUserResponse>>
{
    public int IdUsuario { get; init; }
}
