using FluentValidation;
using LightAppFire.Modules.Catalog.Application.Queries;

namespace LightAppFire.Modules.Catalog.Application.Validators;

/// <summary>
/// Validates <see cref="GetProductByIdQuery"/> instances.
/// </summary>
public sealed class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
{
    /// <summary>Creates validation rules for product retrieval.</summary>
    public GetProductByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .NotEmpty();
    }
}
