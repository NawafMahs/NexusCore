using FluentValidation;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Validator for the DeployRecipeToMachineCommand.
/// </summary>
public sealed class DeployRecipeToMachineCommandValidator : AbstractValidator<DeployRecipeToMachineCommand>
{
    public DeployRecipeToMachineCommandValidator()
    {
        RuleFor(x => x.RecipeId)
            .NotEmpty()
            .WithMessage("Recipe ID is required.");

        RuleFor(x => x.MachineId)
            .NotEmpty()
            .WithMessage("Machine ID is required.");

        RuleFor(x => x.InitiatedBy)
            .NotEmpty()
            .WithMessage("InitiatedBy is required.")
            .MaximumLength(100)
            .WithMessage("InitiatedBy must not exceed 100 characters.");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));

        RuleFor(x => x.TimeoutSeconds)
            .GreaterThan(0)
            .WithMessage("Timeout must be greater than 0 seconds.")
            .LessThanOrEqualTo(600)
            .WithMessage("Timeout must not exceed 600 seconds (10 minutes).");
    }
}
