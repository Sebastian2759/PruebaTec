namespace Domain.QueryModels.Activities;

public class ActivityPagedRow
{
    public long IdActividad { get; init; }
    public DateTime FechaActividad { get; init; }
    public int IdUsuario { get; init; }
    public string NombreCompleto { get; init; } = default!;
    public string DetalleActividad { get; init; } = default!;
    public int TotalRecords { get; init; }
}
