using Application.Base;
using Domain.Contracts.Adapter.Mapper;
using Domain.Contracts.Persistence.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.User.CreateUser;

public class CreateUserCommand(
    IUsersRepository usersRepository,
    IMapperAdapter mapper
) : IRequestHandler<CreateUserRequest, ResponseBase<CreateUserResponse>>
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapperAdapter _mapperAdapter = mapper;

    public async Task<ResponseBase<CreateUserResponse>> Handle(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var entity = _mapperAdapter.Map<CreateUserRequest, UserEntity>(request);

        _usersRepository.Add(entity);
        await _usersRepository.CommitAsync(cancellationToken);

        return new ResponseBase<CreateUserResponse>
        {
            Data = _mapperAdapter.Map<UserEntity, CreateUserResponse>(entity)
        };
    }
}