using Application.Base;
using Application.Common;
using Domain.Contracts.Adapter.Mapper;
using Domain.Contracts.Persistence.Repositories;
using Domain.QueryModels.User;
using Domain.SpParams;
using MediatR;
using System.Net;

namespace Application.UseCases.User.GetUsers;

public class GetUsersQuery(
    IUsersRepository usersRepository,
    IMapperAdapter mapper
) : IRequestHandler<GetUsersRequest, ResponseBase<GetUsersResponse>>
{
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IMapperAdapter _mapperAdapter = mapper;

    public async Task<ResponseBase<GetUsersResponse>> Handle(GetUsersRequest request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _usersRepository.GetUsersPagedAsync(
            new GetUsersSpParams
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Nombre = request.Name,
                Apellido = request.LastName,
                CorreoElectronico = request.Email,
                PaisResidenciaCodigo = request.CountryCode,
                DeseaRecibirInfo = request.WantsInformation,
                IncluirEliminados = request.IncludeDeleted,
                SortColumn = request.SortColumn,
                SortDirection = request.SortDirection
            },
            cancellationToken);

        return new ResponseBase<GetUsersResponse>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Users retrieved successfully.",
            Data = new GetUsersResponse
            {
                Users = new PagedResult<GetUsersItemResponse>
                {
                    Items = (IReadOnlyList<GetUsersItemResponse>)_mapperAdapter.Map<UserPagedRowModel, GetUsersItemResponse>(items),
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = totalCount
                }
            }
        };
    }
}
