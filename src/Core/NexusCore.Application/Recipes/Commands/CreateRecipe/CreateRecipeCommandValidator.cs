using FluentValidation;
using NexusCore.Application.Recipes.Commands.CreateRecipe;

namespace NexusCore.Application.Recipes.Commands.CreateRecipe;

/// <summary>
/// Validator for the CreateRecipeCommand.
/// </summary>
public sealed class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRecipeCommandValidator"/> class.
    /// </summary>
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Recipe name is required.")
            .Length(3, 100).WithMessage("Recipe name must be between 3 and 100 characters.")
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Recipe name cannot be whitespace.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Recipe code is required.")
            .Length(2, 50).WithMessage("Recipe code must be between 2 and 50 characters.")
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("Recipe code cannot be whitespace.")
            .Must(code => code == code.ToUpperInvariant()).WithMessage("Recipe code must be uppercase.");

        RuleFor(x => x.HeatingTemp)
            .GreaterThan(0).WithMessage("Heating temperature must be greater than 0.");

        RuleFor(x => x.CoolingTemp)
            .GreaterThan(0).WithMessage("Cooling temperature must be greater than 0.");

        RuleFor(x => x.PouringTemp)
            .GreaterThan(0).WithMessage("Pouring temperature must be greater than 0.");

        RuleFor(x => x.MachineRef)
            .NotEmpty().WithMessage("Machine reference is required.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));
    }
}
