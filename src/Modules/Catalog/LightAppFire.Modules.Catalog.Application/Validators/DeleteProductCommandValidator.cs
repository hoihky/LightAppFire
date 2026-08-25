using FluentValidation;
using LightAppFire.Modules.Catalog.Application.Commands;

namespace LightAppFire.Modules.Catalog.Application.Validators;

/// <summary>
/// Validates <see cref="DeleteProductCommand"/> instances.
/// </summary>
public sealed class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    /// <summary>Creates validation rules for product deletion.</summary>
    public DeleteProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();
    }
}
