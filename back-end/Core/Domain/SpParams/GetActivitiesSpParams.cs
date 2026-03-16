using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SpParams
{
    public class GetActivitiesSpParams
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int? IdUsuario { get; init; }
        public string? NombreCompleto { get; init; }
        public string? Actividad { get; init; }
        public DateTime? FechaDesde { get; init; }
        public DateTime? FechaHasta { get; init; }
        public string SortColumn { get; init; } = default!;
        public string SortDirection { get; init; } = default!;
    }
}
