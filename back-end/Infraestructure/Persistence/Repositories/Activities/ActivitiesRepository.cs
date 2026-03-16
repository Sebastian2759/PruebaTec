using Domain.Contracts.Persistence.Repositories;
using Domain.Entities;
using Domain.QueryModels.Activities;
using Domain.SpParams;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories.Activities;

public class ActivitiesRepository(AppDbContext db)
    : RepositoryGeneric<ActivityEntity>(db), IActivitiesRepository
{
    private readonly AppDbContext _db = db;

    public async Task<(IReadOnlyList<ActivityPagedRow> Items, int TotalCount)> GetActivitiesPagedAsync(
        GetActivitiesSpParams input,
        CancellationToken ct)
    {
        var p1 = new SqlParameter("@PageNumber", input.PageNumber);
        var p2 = new SqlParameter("@PageSize", input.PageSize);

        var p3 = new SqlParameter("@IdUsuario", System.Data.SqlDbType.Int);
        p3.Value = input.IdUsuario.HasValue ? input.IdUsuario.Value : DBNull.Value;

        var p4 = new SqlParameter("@NombreCompleto", System.Data.SqlDbType.NVarChar, 201);
        p4.Value = string.IsNullOrWhiteSpace(input.NombreCompleto) ? DBNull.Value : input.NombreCompleto;

        var p5 = new SqlParameter("@Actividad", System.Data.SqlDbType.NVarChar, 200);
        p5.Value = string.IsNullOrWhiteSpace(input.Actividad) ? DBNull.Value : input.Actividad;

        var p6 = new SqlParameter("@FechaDesde", System.Data.SqlDbType.DateTime2);
        p6.Value = input.FechaDesde.HasValue ? input.FechaDesde.Value : DBNull.Value;

        var p7 = new SqlParameter("@FechaHasta", System.Data.SqlDbType.DateTime2);
        p7.Value = input.FechaHasta.HasValue ? input.FechaHasta.Value : DBNull.Value;

        var p8 = new SqlParameter("@SortColumn", input.SortColumn);
        var p9 = new SqlParameter("@SortDirection", input.SortDirection);

        const string sql = @"EXEC audit.usp_Actividades_GetPaged
                @PageNumber,
                @PageSize,
                @IdUsuario,
                @NombreCompleto,
                @Actividad,
                @FechaDesde,
                @FechaHasta,
                @SortColumn,
                @SortDirection";

        var rows = await _db.ActivityPagedRows
            .FromSqlRaw(sql, p1, p2, p3, p4, p5, p6, p7, p8, p9)
            .AsNoTracking()
            .ToListAsync(ct);

        var total = rows.FirstOrDefault()?.TotalRecords ?? 0;
        return (rows, total);
    }
}
