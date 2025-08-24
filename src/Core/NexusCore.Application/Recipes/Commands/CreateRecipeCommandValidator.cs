using FluentValidation;

namespace NexusCore.Application.Recipes.Commands;

/// <summary>
/// Validator for CreateRecipeCommand.
/// </summary>
public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Recipe name is required.")
            .MaximumLength(100)
            .WithMessage("Recipe name cannot exceed 100 characters.");

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Recipe code is required.")
            .MaximumLength(20)
            .WithMessage("Recipe code cannot exceed 20 characters.")
            .Matches("^[A-Z0-9-_]+$")
            .WithMessage("Recipe code can only contain uppercase letters, numbers, hyphens, and underscores.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Recipe description cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.TargetMachineId)
            .NotEmpty()
            .WithMessage("Target machine ID is required.");

        RuleFor(x => x.CreatedBy)
            .NotEmpty()
            .WithMessage("Created by is required.")
            .MaximumLength(100)
            .WithMessage("Created by cannot exceed 100 characters.");

        RuleFor(x => x.HeatingGoal)
            .GreaterThan(0)
            .WithMessage("Heating goal must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("Heating goal cannot exceed 100°C.")
            .When(x => x.HeatingGoal.HasValue);

        RuleFor(x => x.CoolingGoal)
            .GreaterThan(0)
            .WithMessage("Cooling goal must be greater than 0.")
            .LessThanOrEqualTo(50)
            .WithMessage("Cooling goal cannot exceed 50°C.")
            .When(x => x.CoolingGoal.HasValue);

        RuleFor(x => x.PouringGoal)
            .GreaterThan(0)
            .WithMessage("Pouring goal must be greater than 0.")
            .LessThanOrEqualTo(60)
            .WithMessage("Pouring goal cannot exceed 60°C.")
            .When(x => x.PouringGoal.HasValue);

        RuleFor(x => x.MixerSpeed)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Mixer speed cannot be negative.")
            .LessThanOrEqualTo(100)
            .WithMessage("Mixer speed cannot exceed 100%.")
            .When(x => x.MixerSpeed.HasValue);

        RuleFor(x => x.VibrationIntensity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Vibration intensity cannot be negative.")
            .LessThanOrEqualTo(100)
            .WithMessage("Vibration intensity cannot exceed 100%.")
            .When(x => x.VibrationIntensity.HasValue);

        RuleFor(x => x.TemperatureTolerance)
            .GreaterThan(0)
            .WithMessage("Temperature tolerance must be greater than 0.")
            .LessThanOrEqualTo(10)
            .WithMessage("Temperature tolerance cannot exceed 10°C.")
            .When(x => x.TemperatureTolerance.HasValue);

        // Validate temperature relationships
        RuleFor(x => x)
            .Must(HaveValidTemperatureRelationships)
            .WithMessage("Cooling goal must be less than heating goal, and pouring goal must be between cooling and heating goals.")
            .When(x => x.HeatingGoal.HasValue && x.CoolingGoal.HasValue && x.PouringGoal.HasValue);

        // Validate steps
        RuleFor(x => x.Steps)
            .NotEmpty()
            .WithMessage("At least one recipe step is required.")
            .When(x => x.EnableMachineIntegration);

        RuleForEach(x => x.Steps)
            .SetValidator(new CreateRecipeStepDtoValidator());

        // Validate step numbers are sequential and start from 1
        RuleFor(x => x.Steps)
            .Must(HaveSequentialStepNumbers)
            .WithMessage("Step numbers must be sequential starting from 1.")
            .When(x => x.Steps.Any());

        // Validate first step has machine connection when integration is enabled
        RuleFor(x => x.Steps)
            .Must((command, steps) => HasValidFirstStepMachine(command, steps))
            .WithMessage("First step must be connected to the target machine when Machine integration is enabled.")
            .When(x => x.EnableMachineIntegration && x.Steps.Any());
    }

    private static bool HaveValidTemperatureRelationships(CreateRecipeCommand command)
    {
        if (!command.HeatingGoal.HasValue || !command.CoolingGoal.HasValue || !command.PouringGoal.HasValue)
            return true; // Skip validation if any temperature is not set

        return command.CoolingGoal < command.HeatingGoal &&
               command.PouringGoal >= command.CoolingGoal &&
               command.PouringGoal <= command.HeatingGoal;
    }

    private static bool HaveSequentialStepNumbers(List<CreateRecipeStepDto> steps)
    {
        if (!steps.Any()) return true;

        var sortedSteps = steps.OrderBy(s => s.StepNumber).ToList();
        
        for (int i = 0; i < sortedSteps.Count; i++)
        {
            if (sortedSteps[i].StepNumber != i + 1)
                return false;
        }

        return true;
    }

    private static bool HasValidFirstStepMachine(CreateRecipeCommand command, List<CreateRecipeStepDto> steps)
    {
        if (!command.EnableMachineIntegration || !steps.Any())
            return true;

        var firstStep = steps.FirstOrDefault(s => s.StepNumber == 1);
        if (firstStep == null) return true;

        // First step must either have a machine ID or use the recipe's target machine
        return firstStep.MachineId.HasValue || command.TargetMachineId != Guid.Empty;
    }
}

/// <summary>
/// Validator for CreateRecipeStepDto.
/// </summary>
public class CreateRecipeStepDtoValidator : AbstractValidator<CreateRecipeStepDto>
{
    public CreateRecipeStepDtoValidator()
    {
        RuleFor(x => x.StepNumber)
            .GreaterThan(0)
            .WithMessage("Step number must be greater than 0.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Step description is required.")
            .MaximumLength(200)
            .WithMessage("Step description cannot exceed 200 characters.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .WithMessage("Step duration must be greater than 0 minutes.")
            .LessThanOrEqualTo(480)
            .WithMessage("Step duration cannot exceed 8 hours (480 minutes).");

        RuleFor(x => x.TargetTemperature)
            .GreaterThan(0)
            .WithMessage("Target temperature must be greater than 0.")
            .LessThanOrEqualTo(100)
            .WithMessage("Target temperature cannot exceed 100°C.")
            .When(x => x.TargetTemperature.HasValue);
    }
}
