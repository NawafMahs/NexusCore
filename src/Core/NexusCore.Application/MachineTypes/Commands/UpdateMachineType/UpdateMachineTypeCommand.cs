using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.MachineTypes.Commands.UpdateMachineType;

/// <summary>
/// Command to update an existing machine type.
/// </summary>
public sealed record UpdateMachineTypeCommand : IRequest<Result>
{
    /// <summary>
    /// Gets the machine type ID.
    /// </summary>
    public Guid Id { get; init; }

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


