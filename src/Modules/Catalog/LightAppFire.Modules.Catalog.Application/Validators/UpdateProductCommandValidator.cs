using FluentValidation;
using LightAppFire.Modules.Catalog.Application.Commands;

namespace LightAppFire.Modules.Catalog.Application.Validators;

/// <summary>
/// Validates <see cref="UpdateProductCommand"/> instances.
/// </summary>
public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    /// <summary>Creates validation rules for product updates.</summary>
    public UpdateProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Price)
            .GreaterThanOrEqualTo(0m);
    }
}
