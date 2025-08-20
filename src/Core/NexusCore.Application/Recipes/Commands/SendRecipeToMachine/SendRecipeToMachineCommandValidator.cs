using FluentValidation;

namespace NexusCore.Application.Recipes.Commands.SendRecipeToMachine;

/// <summary>
/// Validator for the SendRecipeToMachineCommand.
/// </summary>
public sealed class SendRecipeToMachineCommandValidator : AbstractValidator<SendRecipeToMachineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendRecipeToMachineCommandValidator"/> class.
    /// </summary>
    public SendRecipeToMachineCommandValidator()
    {
        RuleFor(x => x.RecipeId)
            .NotEmpty()
            .WithMessage("Recipe ID is required.");

        RuleFor(x => x.MachineId)
            .NotEmpty()
            .WithMessage("Machine ID is required.")
            .MaximumLength(50)
            .WithMessage("Machine ID must not exceed 50 characters.")
            .Matches("^[A-Z0-9-_]+$")
            .WithMessage("Machine ID must contain only uppercase letters, numbers, hyphens, and underscores.");

        RuleFor(x => x.InitiatedBy)
            .NotEmpty()
            .WithMessage("Initiated by is required.")
            .MaximumLength(100)
            .WithMessage("Initiated by must not exceed 100 characters.")
            .EmailAddress()
            .WithMessage("Initiated by must be a valid email address.");
    }
}
