using FluentValidation;

namespace NexusCore.Application.Recipes.Queries;

/// <summary>
/// Validator for the SynchronizeRecipesWithMachineQuery.
/// </summary>
public sealed class SynchronizeRecipesWithMachineQueryValidator : AbstractValidator<SynchronizeRecipesWithMachineQuery>
{
    public SynchronizeRecipesWithMachineQueryValidator()
    {
        RuleFor(x => x.MachineId)
            .NotEmpty()
            .WithMessage("Machine ID is required.");

        RuleFor(x => x.InitiatedBy)
            .NotEmpty()
            .WithMessage("InitiatedBy is required.")
            .MaximumLength(100)
            .WithMessage("InitiatedBy must not exceed 100 characters.");

        RuleFor(x => x.TimeoutSeconds)
            .GreaterThan(0)
            .WithMessage("Timeout must be greater than 0 seconds.")
            .LessThanOrEqualTo(600)
            .WithMessage("Timeout must not exceed 600 seconds (10 minutes).");
    }
}
