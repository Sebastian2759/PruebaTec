namespace Domain.QueryModels.User;

public class UserPagedRowModel
{
    public int IdUsuario { get; init; }
    public string Nombre { get; init; } = default!;
    public string Apellido { get; init; } = default!;
    public string CorreoElectronico { get; init; } = default!;
    public DateTime FechaNacimiento { get; init; }
    public string? Telefono { get; init; }
    public string PaisResidenciaCodigo { get; init; } = default!;
    public bool DeseaRecibirInfo { get; init; }
    public bool IsDeleted { get; init; }
    public DateTime CreatedAt { get; init; }
    public int TotalRecords { get; init; }
}
