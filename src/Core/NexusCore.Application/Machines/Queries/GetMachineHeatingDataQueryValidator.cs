using FluentValidation;

namespace NexusCore.Application.Machines.Queries;

/// <summary>
/// Validator for the GetMachineHeatingDataQuery.
/// </summary>
public sealed class GetMachineHeatingDataQueryValidator : AbstractValidator<GetMachineHeatingDataQuery>
{
    public GetMachineHeatingDataQueryValidator()
    {
        RuleFor(x => x.MachineId)
            .NotEmpty()
            .WithMessage("Machine ID is required.");

        RuleFor(x => x.RequestedBy)
            .NotEmpty()
            .WithMessage("RequestedBy is required.")
            .MaximumLength(100)
            .WithMessage("RequestedBy must not exceed 100 characters.");

        RuleFor(x => x.HistoricalDataHours)
            .GreaterThan(0)
            .WithMessage("Historical data hours must be greater than 0.")
            .LessThanOrEqualTo(168) // 7 days max
            .WithMessage("Historical data hours must not exceed 168 hours (7 days).");

        RuleFor(x => x.TimeoutSeconds)
            .GreaterThan(0)
            .WithMessage("Timeout must be greater than 0 seconds.")
            .LessThanOrEqualTo(300)
            .WithMessage("Timeout must not exceed 300 seconds (5 minutes).");
    }
}
