using Application.Base;
using MediatR;

namespace Application.UseCases.User.GetUserById;

public sealed class GetUserByIdRequest : IRequest<ResponseBase<GetUserByIdResponse>>
{
    public int IdUsuario { get; init; }
}
