using MediatR;
using NexusCore.Application.MachineTypes.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.MachineTypes.Commands.CreateMachineType;

/// <summary>
/// Command to create a new machine type in the system.
/// </summary>
public sealed record CreateMachineTypeCommand : IRequest<Result<CreateMachineTypeResponse>>
{
    /// <summary>
    /// Gets the machine type name.
    /// </summary>
    public string TypeName { get; init; } = default!;

    /// <summary>
    /// Gets the machine type description.
    /// </summary>
    public string Description { get; init; } = default!;

    /// <summary>
    /// Gets the manufacturer name.
    /// </summary>
    public string Manufacturer { get; init; } = default!;

    /// <summary>
    /// Gets the model series.
    /// </summary>
    public string ModelSeries { get; init; } = default!;

    /// <summary>
    /// Gets the maximum power capacity in watts.
    /// </summary>
    public decimal MaxPowerCapacity { get; init; }

    /// <summary>
    /// Gets the voltage range.
    /// </summary>
    public string VoltageRange { get; init; } = default!;

    /// <summary>
    /// Gets the frequency range.
    /// </summary>
    public string FrequencyRange { get; init; } = default!;

    /// <summary>
    /// Gets the weight in kilograms.
    /// </summary>
    public decimal Weight { get; init; }

    /// <summary>
    /// Gets the dimensions.
    /// </summary>
    public string Dimensions { get; init; } = default!;

    /// <summary>
    /// Gets the safety features.
    /// </summary>
    public string SafetyFeatures { get; init; } = default!;

    /// <summary>
    /// Gets the maintenance requirements.
    /// </summary>
    public string MaintenanceRequirements { get; init; } = default!;
}


