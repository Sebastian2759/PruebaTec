using Application.Base;
using Domain.Contracts.Adapter.Mapper;
using Domain.Contracts.Persistence.Repositories;
using MediatR;
using System.Net;

namespace Application.UseCases.User.GetUserById;

public class GetUserByIdQuery(
  IUsersRepository usersRepository,
  IMapperAdapter mapper
) : IRequestHandler<GetUserByIdRequest, ResponseBase<GetUserByIdResponse>>
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapperAdapter _mapperAdapter = mapper;

    public async Task<ResponseBase<GetUserByIdResponse>> Handle(GetUserByIdRequest request, CancellationToken cancellationToken)
    {

        var entity = _usersRepository
            .FindBy(x => x.Id == request.IdUsuario)
            .FirstOrDefault();

        if (entity is null)
        {
            return new ResponseBase<GetUserByIdResponse>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = "User not found.",
                Data = null!
            };
        }

        return new ResponseBase<GetUserByIdResponse>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "User retrieved successfully.",
            Data = _mapperAdapter.Map<Domain.Entities.UserEntity, GetUserByIdResponse>(entity)
        };
    }
}