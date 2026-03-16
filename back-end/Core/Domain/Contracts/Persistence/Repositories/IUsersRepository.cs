using Domain.Base.Interface;
using Domain.Entities;
using Domain.QueryModels.User;
using Domain.SpParams;

namespace Domain.Contracts.Persistence.Repositories;

public interface IUsersRepository : IRepositoryGeneric<UserEntity>
{
    Task<(IReadOnlyList<UserPagedRowModel> Items, int TotalCount)> GetUsersPagedAsync(
           GetUsersSpParams input,
           CancellationToken ct);

    Task<int> CommitAsync(CancellationToken ct);
}
