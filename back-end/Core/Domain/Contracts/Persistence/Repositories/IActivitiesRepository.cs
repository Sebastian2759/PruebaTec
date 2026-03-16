using Domain.Base.Interface;
using Domain.Entities;
using Domain.QueryModels.Activities;
using Domain.SpParams;

namespace Domain.Contracts.Persistence.Repositories;

public interface IActivitiesRepository : IRepositoryGeneric<ActivityEntity>
{
    Task<(IReadOnlyList<ActivityPagedRow> Items, int TotalCount)> GetActivitiesPagedAsync(
        GetActivitiesSpParams input,
        CancellationToken ct);
}
