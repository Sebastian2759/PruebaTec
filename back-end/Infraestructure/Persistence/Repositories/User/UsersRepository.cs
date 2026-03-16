using Domain.Contracts.Persistence.Repositories;
using Domain.Entities;
using Domain.QueryModels.User;
using Domain.SpParams;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Persistence.Base;
using Persistence.Context;

namespace Persistence.Repositories.User;

public class UsersRepository(AppDbContext db)
    : RepositoryGeneric<UserEntity>(db), IUsersRepository
{
    private readonly AppDbContext _db = db;

    public async Task<(IReadOnlyList<UserPagedRowModel> Items, int TotalCount)> GetUsersPagedAsync(
        GetUsersSpParams input,
        CancellationToken ct)
    {
        var p1 = new SqlParameter("@PageNumber", input.PageNumber);
        var p2 = new SqlParameter("@PageSize", input.PageSize);

        var p3 = new SqlParameter("@Nombre", System.Data.SqlDbType.NVarChar, 100);
        p3.Value = string.IsNullOrWhiteSpace(input.Nombre) ? DBNull.Value : input.Nombre;

        var p4 = new SqlParameter("@Apellido", System.Data.SqlDbType.NVarChar, 100);
        p4.Value = string.IsNullOrWhiteSpace(input.Apellido) ? DBNull.Value : input.Apellido;

        var p5 = new SqlParameter("@CorreoElectronico", System.Data.SqlDbType.NVarChar, 255);
        p5.Value = string.IsNullOrWhiteSpace(input.CorreoElectronico) ? DBNull.Value : input.CorreoElectronico;

        var p6 = new SqlParameter("@PaisResidenciaCodigo", System.Data.SqlDbType.Char, 3);
        p6.Value = string.IsNullOrWhiteSpace(input.PaisResidenciaCodigo) ? DBNull.Value : input.PaisResidenciaCodigo;

        var p7 = new SqlParameter("@DeseaRecibirInfo", System.Data.SqlDbType.Bit);
        p7.Value = input.DeseaRecibirInfo.HasValue ? input.DeseaRecibirInfo.Value : DBNull.Value;

        var p8 = new SqlParameter("@IncluirEliminados", input.IncluirEliminados);
        var p9 = new SqlParameter("@SortColumn", input.SortColumn);
        var p10 = new SqlParameter("@SortDirection", input.SortDirection);

        const string sql = @"EXEC app.usp_Usuarios_GetPaged
                @PageNumber,
                @PageSize,
                @Nombre,
                @Apellido,
                @CorreoElectronico,
                @PaisResidenciaCodigo,
                @DeseaRecibirInfo,
                @IncluirEliminados,
                @SortColumn,
                @SortDirection";

        var rows = await _db.UserPagedRows
            .FromSqlRaw(sql, p1, p2, p3, p4, p5, p6, p7, p8, p9, p10)
            .AsNoTracking()
            .ToListAsync(ct);

        var total = rows.FirstOrDefault()?.TotalRecords ?? 0;
        return (rows, total);
    }

    public Task<int> CommitAsync(CancellationToken ct)
        => _db.SaveChangesAsync(ct);
}
