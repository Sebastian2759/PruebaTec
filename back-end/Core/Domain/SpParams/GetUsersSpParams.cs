using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SpParams
{
    public class GetUsersSpParams
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public string? Nombre { get; init; }
        public string? Apellido { get; init; }
        public string? CorreoElectronico { get; init; }
        public string? PaisResidenciaCodigo { get; init; }
        public bool? DeseaRecibirInfo { get; init; }
        public bool IncluirEliminados { get; init; }
        public string SortColumn { get; init; } = default!;
        public string SortDirection { get; init; } = default!;
    }
}
