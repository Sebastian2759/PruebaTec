using Application.Base;
using Application.UseCases.User.DeleteUser;
using Domain.Contracts.Adapter.Mapper;
using Domain.Contracts.Persistence.Repositories;
using Domain.Entities;
using MediatR;
using System.Net;

namespace Application.UseCases.User.UpdateUser;

public class UpdateUserCommand(
     IUsersRepository usersRepository,
     IMapperAdapter mapper
 ) : IRequestHandler<UpdateUserRequest, ResponseBase<UpdateUserResponse>>
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapperAdapter _mapperAdapter = mapper;

    public async Task<ResponseBase<UpdateUserResponse>> Handle(UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var entity = _usersRepository
            .FindBy(x => x.Id == request.Id && !x.IsDeleted)
            .FirstOrDefault();

        if (entity is null)
        {
            return new ResponseBase<UpdateUserResponse>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = "User not found.",
                Data = null!
            };
        }

        entity.Name = request.Name.Trim();
        entity.LastName = request.LastName.Trim();
        entity.Email = request.Email.Trim().ToLowerInvariant();
        entity.BirthDate = request.BirthDate;
        entity.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        entity.CountryCode = request.CountryCode.Trim().ToUpperInvariant();
        entity.WantsInformation = request.WantsInformation;
        _usersRepository.Edit(entity);
        await _usersRepository.CommitAsync(cancellationToken);

        return new ResponseBase<UpdateUserResponse>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "User updated successfully.",
            Data = _mapperAdapter.Map<UserEntity, UpdateUserResponse>(entity)
        };
    }
}

