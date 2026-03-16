using Application.Base;
using Domain.Contracts.Adapter.Mapper;
using Domain.Contracts.Persistence.Repositories;
using MediatR;
using System.Net;

namespace Application.UseCases.User.DeleteUser;

public class DeleteUserCommand(
     IUsersRepository usersRepository,
     IMapperAdapter mapper
 ) : IRequestHandler<DeleteUserRequest, ResponseBase<DeleteUserResponse>>
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapperAdapter _mapperAdapter = mapper;

    public async Task<ResponseBase<DeleteUserResponse>> Handle(DeleteUserRequest request, CancellationToken cancellationToken)
    {
        var entity = _usersRepository
            .FindBy(x => x.Id == request.IdUsuario && !x.IsDeleted)
            .FirstOrDefault();

        if (entity is null)
        {
            return new ResponseBase<DeleteUserResponse>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = "User not found.",
                Data = null!
            };
        }

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;

        _usersRepository.Edit(entity);
        await _usersRepository.CommitAsync(cancellationToken);

        return new ResponseBase<DeleteUserResponse>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "User deleted successfully.",
            Data = _mapperAdapter.Map<Domain.Entities.UserEntity, DeleteUserResponse>(entity)
        };
    }
}