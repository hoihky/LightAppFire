using FluentValidation;
using LightAppFire.Modules.Catalog.Application.Commands;

namespace LightAppFire.Modules.Catalog.Application.Validators;

/// <summary>
/// Validates <see cref="CreateProductCommand"/> instances.
/// </summary>
public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    /// <summary>Creates validation rules for product creation.</summary>
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Price)
            .GreaterThanOrEqualTo(0m);
    }
}
