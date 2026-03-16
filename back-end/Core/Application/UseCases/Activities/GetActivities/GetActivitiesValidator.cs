using FluentValidation;

namespace Application.UseCases.Activities.GetActivities;

public sealed class GetActivitiesValidator : AbstractValidator<GetActivitiesRequest>
{
    private static readonly string[] AllowedSortColumns =
    [
        "IdActividad",
        "CreateDate",
        "NombreCompleto",
        "Actividad"
    ];

    public GetActivitiesValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 200);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.SortDirection)
            .NotEmpty()
            .Must(x => x.Equals("ASC", StringComparison.OrdinalIgnoreCase)
                    || x.Equals("DESC", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be ASC or DESC.");

        RuleFor(x => x.SortColumn)
            .NotEmpty()
            .Must(x => AllowedSortColumns.Contains(x))
            .WithMessage("Invalid SortColumn.");

        RuleFor(x => x)
            .Must(x => !x.DateFrom.HasValue || !x.DateTo.HasValue || x.DateFrom <= x.DateTo)
            .WithMessage("DateFrom cannot be greater than DateTo.");

        RuleFor(x => x.FullName)
            .MaximumLength(201)
            .When(x => !string.IsNullOrWhiteSpace(x.FullName));

        RuleFor(x => x.Activity)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Activity));
    }
}