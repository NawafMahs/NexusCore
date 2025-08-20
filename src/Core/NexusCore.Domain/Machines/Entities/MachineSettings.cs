using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents machine settings for power and electrical configuration.
/// </summary>
public class MachineSettings : BaseEntity
{
    /// <summary>
    /// Gets the machine this settings belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the grid frequency in Hz.
    /// </summary>
    public decimal GridFrequency { get; private set; }

    /// <summary>
    /// Gets the number of phases.
    /// </summary>
    public int PhaseNumber { get; private set; }

    /// <summary>
    /// Gets the external power setting.
    /// </summary>
    public decimal ExternalPower { get; private set; }

    /// <summary>
    /// Gets the phase voltage.
    /// </summary>
    public decimal PhaseVoltage { get; private set; }

    /// <summary>
    /// Gets when this settings was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this settings was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets whether this settings is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineSettings"/> class.
    /// </summary>
    /// <param name="machine">The machine this settings belongs to.</param>
    /// <param name="gridFrequency">Grid frequency in Hz.</param>
    /// <param name="phaseNumber">Number of phases.</param>
    /// <param name="externalPower">External power setting.</param>
    /// <param name="phaseVoltage">Phase voltage.</param>
    public MachineSettings(
        Machine machine,
        decimal gridFrequency,
        int phaseNumber,
        decimal externalPower,
        decimal phaseVoltage)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        SetElectricalParameters(gridFrequency, phaseNumber, externalPower, phaseVoltage);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineSettings() { }

    /// <summary>
    /// Sets the electrical parameters.
    /// </summary>
    /// <param name="gridFrequency">Grid frequency in Hz.</param>
    /// <param name="phaseNumber">Number of phases.</param>
    /// <param name="externalPower">External power setting.</param>
    /// <param name="phaseVoltage">Phase voltage.</param>
    public void SetElectricalParameters(
        decimal gridFrequency,
        int phaseNumber,
        decimal externalPower,
        decimal phaseVoltage)
    {
        ValidateGridFrequency(gridFrequency);
        ValidatePhaseNumber(phaseNumber);
        ValidateExternalPower(externalPower);
        ValidatePhaseVoltage(phaseVoltage);

        GridFrequency = gridFrequency;
        PhaseNumber = phaseNumber;
        ExternalPower = externalPower;
        PhaseVoltage = phaseVoltage;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this settings.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this settings.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the total power consumption estimate.
    /// </summary>
    /// <returns>Estimated power consumption in watts.</returns>
    public decimal GetEstimatedPowerConsumption()
    {
        return PhaseVoltage * ExternalPower * PhaseNumber;
    }

    /// <summary>
    /// Validates if the electrical configuration is safe.
    /// </summary>
    /// <returns>True if the configuration is within safe parameters.</returns>
    public bool IsSafeConfiguration()
    {
        // Check for common safe electrical configurations
        if (PhaseNumber == 1 && PhaseVoltage > 240)
            return false;

        if (PhaseNumber == 3 && PhaseVoltage > 480)
            return false;

        if (ExternalPower > 50) // More than 50A might be dangerous
            return false;

        return true;
    }

    private static void ValidateGridFrequency(decimal frequency)
    {
        if (frequency != 50m && frequency != 60m)
            throw new ArgumentException("Grid frequency must be either 50Hz or 60Hz.", nameof(frequency));
    }

    private static void ValidatePhaseNumber(int phases)
    {
        if (phases != 1 && phases != 3)
            throw new ArgumentException("Phase number must be either 1 or 3.", nameof(phases));
    }

    private static void ValidateExternalPower(decimal power)
    {
        if (power < 0 || power > 100)
            throw new ArgumentException("External power must be between 0 and 100 amps.", nameof(power));
    }

    private static void ValidatePhaseVoltage(decimal voltage)
    {
        if (voltage < 100 || voltage > 600)
            throw new ArgumentException("Phase voltage must be between 100V and 600V.", nameof(voltage));
    }
}
