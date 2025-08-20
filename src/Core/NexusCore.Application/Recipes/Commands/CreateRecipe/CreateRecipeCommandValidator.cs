using FluentValidation;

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
            .NotEmpty()
            .WithMessage("Recipe name is required.")
            .MaximumLength(100)
            .WithMessage("Recipe name must not exceed 100 characters.");

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Recipe code is required.")
            .MaximumLength(50)
            .WithMessage("Recipe code must not exceed 50 characters.")
            .Matches("^[A-Z0-9-_]+$")
            .WithMessage("Recipe code must contain only uppercase letters, numbers, hyphens, and underscores.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        // Temperature validations for chocolate tempering
        RuleFor(x => x.TankTemperature)
            .InclusiveBetween(20m, 80m)
            .WithMessage("Tank temperature must be between 20°C and 80°C for chocolate tempering.");

        RuleFor(x => x.FountainTemperature)
            .InclusiveBetween(20m, 60m)
            .WithMessage("Fountain temperature must be between 20°C and 60°C for chocolate tempering.");

        RuleFor(x => x.MoldHeaterTemperature)
            .InclusiveBetween(15m, 40m)
            .WithMessage("Mold heater temperature must be between 15°C and 40°C.");

        RuleFor(x => x.VibrationHeaterTemperature)
            .InclusiveBetween(15m, 40m)
            .WithMessage("Vibration heater temperature must be between 15°C and 40°C.");

        RuleFor(x => x.HeatingGoal)
            .InclusiveBetween(20m, 80m)
            .WithMessage("Heating goal temperature must be between 20°C and 80°C.");

        RuleFor(x => x.CoolingGoal)
            .InclusiveBetween(15m, 35m)
            .WithMessage("Cooling goal temperature must be between 15°C and 35°C.");

        RuleFor(x => x.PouringGoal)
            .InclusiveBetween(20m, 60m)
            .WithMessage("Pouring goal temperature must be between 20°C and 60°C.");

        // Equipment control validations
        RuleFor(x => x.MixerSpeed)
            .InclusiveBetween(0m, 100m)
            .WithMessage("Mixer speed must be between 0% and 100%.");

        RuleFor(x => x.VibrationIntensity)
            .InclusiveBetween(0m, 100m)
            .WithMessage("Vibration intensity must be between 0% and 100%.");

        RuleFor(x => x.PedalOnTimerSeconds)
            .InclusiveBetween(0, 300)
            .WithMessage("Pedal on timer must be between 0 and 300 seconds.");

        RuleFor(x => x.EstimatedCycleTimeMinutes)
            .InclusiveBetween(1, 480)
            .WithMessage("Estimated cycle time must be between 1 and 480 minutes.");

        // Business logic validations
        RuleFor(x => x)
            .Must(HaveValidTemperatureSequence)
            .WithMessage("Temperature sequence is invalid for chocolate tempering. Tank temperature must be higher than cooling goal, and pouring goal must be between cooling and tank temperatures.")
            .WithName("TemperatureSequence");

        RuleFor(x => x)
            .Must(HaveReasonableFountainTemperature)
            .WithMessage("Fountain temperature should be suitable for chocolate flow (between 25°C and 45°C).")
            .WithName("FountainTemperature");
    }

    /// <summary>
    /// Validates that the temperature sequence is logical for chocolate tempering.
    /// </summary>
    /// <param name="command">The command to validate.</param>
    /// <returns>True if the temperature sequence is valid.</returns>
    private static bool HaveValidTemperatureSequence(CreateRecipeCommand command)
    {
        // Check temperature sequence for proper chocolate tempering
        if (command.TankTemperature <= command.CoolingGoal)
            return false;

        if (command.PouringGoal <= command.CoolingGoal)
            return false;

        if (command.PouringGoal >= command.TankTemperature)
            return false;

        return true;
    }

    /// <summary>
    /// Validates that the fountain temperature is reasonable for chocolate flow.
    /// </summary>
    /// <param name="command">The command to validate.</param>
    /// <returns>True if the fountain temperature is reasonable.</returns>
    private static bool HaveReasonableFountainTemperature(CreateRecipeCommand command)
    {
        return command.FountainTemperature >= 25m && command.FountainTemperature <= 45m;
    }
}
