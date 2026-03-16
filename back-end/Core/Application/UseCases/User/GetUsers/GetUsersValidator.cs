using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.User.GetUsers
{
    public sealed class GetUsersValidator : AbstractValidator<GetUsersRequest>
    {
        private static readonly string[] AllowedSortColumns =
        [
            "IdUsuario",
        "Nombre",
        "Apellido",
        "CorreoElectronico",
        "FechaNacimiento",
        "PaisResidenciaCodigo",
        "DeseaRecibirInfo",
        "CreatedAt"
        ];

        public GetUsersValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 200);

            RuleFor(x => x.SortDirection)
                .NotEmpty()
                .Must(x => x.Equals("ASC", StringComparison.OrdinalIgnoreCase)
                        || x.Equals("DESC", StringComparison.OrdinalIgnoreCase))
                .WithMessage("SortDirection must be ASC or DESC.");

            RuleFor(x => x.SortColumn)
                .NotEmpty()
                .Must(x => AllowedSortColumns.Contains(x))
                .WithMessage("Invalid SortColumn.");

            RuleFor(x => x.CountryCode)
                .Length(3)
                .Matches(@"^[A-Z]{3}$")
                .When(x => !string.IsNullOrWhiteSpace(x.CountryCode));

            RuleFor(x => x.Name)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x.LastName)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.LastName));

            RuleFor(x => x.Email)
                .MaximumLength(255)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
        }
    }
}
