using FluentValidation;
using LightAppFire.Modules.Catalog.Application.Queries;

namespace LightAppFire.Modules.Catalog.Application.Validators;

/// <summary>
/// Validates <see cref="ListProductsQuery"/> instances.
/// </summary>
public sealed class ListProductsQueryValidator : AbstractValidator<ListProductsQuery>
{
    /// <summary>Creates validation rules for product listing.</summary>
    public ListProductsQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
