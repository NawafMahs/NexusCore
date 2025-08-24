using FluentValidation;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Validator for the ReadRecipesFromMachineCommand.
/// </summary>
public sealed class ReadRecipesFromMachineCommandValidator : AbstractValidator<ReadRecipesFromMachineCommand>
{
    public ReadRecipesFromMachineCommandValidator()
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
            .LessThanOrEqualTo(300)
            .WithMessage("Timeout must not exceed 300 seconds (5 minutes).");
    }
}
