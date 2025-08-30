namespace NexusCore.Query.QueriesModel.MachineType;

/// <summary>
/// Represents the query parameters for retrieving machine types with filtering, searching,
/// paging, and sorting options.
/// </summary>
/// <param name="Id">The machine type ID.</param>
/// <param name="TypeName">The machine type name.</param>
/// <param name="Description">The machine type description.</param>
/// <param name="Manufacturer">The manufacturer name.</param>
/// <param name="ModelSeries">The model series.</param>
/// <param name="MaxPowerCapacity">The maximum power capacity in watts.</param>
/// <param name="VoltageRange">The voltage range.</param>
/// <param name="FrequencyRange">The frequency range.</param>
/// <param name="Weight">The weight in kilograms.</param>
/// <param name="Dimensions">The dimensions.</param>
/// <param name="SafetyFeatures">The safety features.</param>
/// <param name="MaintenanceRequirements">The maintenance requirements.</param>
/// <param name="IsActive">Whether the machine type is active.</param>
/// <param name="CreatedAt">When the machine type was created.</param>
/// <param name="UpdatedAt">When the machine type was last updated.</param>
public record MachineTypeQueryModel(
    Guid Id,
    string TypeName,
    string Description,
    string Manufacturer,
    string ModelSeries,
    decimal MaxPowerCapacity,
    string VoltageRange,
    string FrequencyRange,
    decimal Weight,
    string Dimensions,
    string SafetyFeatures,
    string MaintenanceRequirements,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);


