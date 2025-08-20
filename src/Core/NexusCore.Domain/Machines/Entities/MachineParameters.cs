using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents machine operational parameters for chocolate tempering.
/// </summary>
public class MachineParameters : BaseEntity
{
    /// <summary>
    /// Gets the machine this parameters belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the tank maximum heating temperature.
    /// </summary>
    public decimal TankMaxHeating { get; private set; }

    /// <summary>
    /// Gets the pump maximum heating temperature.
    /// </summary>
    public decimal PumpMaxHeating { get; private set; }

    /// <summary>
    /// Gets the pump minimum heating temperature.
    /// </summary>
    public decimal PumpMinHeating { get; private set; }

    /// <summary>
    /// Gets the pump delay in seconds.
    /// </summary>
    public int PumpDelaySeconds { get; private set; }

    /// <summary>
    /// Gets the heating delay in seconds.
    /// </summary>
    public int HeatingDelaySeconds { get; private set; }

    /// <summary>
    /// Gets the cooling delay in seconds.
    /// </summary>
    public int CoolingDelaySeconds { get; private set; }

    /// <summary>
    /// Gets the pouring delay in seconds.
    /// </summary>
    public int PouringDelaySeconds { get; private set; }

    /// <summary>
    /// Gets the absolute minimum timer in seconds.
    /// </summary>
    public int AbsoluteMinTimerSeconds { get; private set; }

    /// <summary>
    /// Gets the pre-heating temperature.
    /// </summary>
    public decimal PreHeatingTemperature { get; private set; }

    /// <summary>
    /// Gets the first set temperature.
    /// </summary>
    public decimal SetTemperature1 { get; private set; }

    /// <summary>
    /// Gets the second set temperature.
    /// </summary>
    public decimal SetTemperature2 { get; private set; }

    /// <summary>
    /// Gets the third set temperature.
    /// </summary>
    public decimal SetTemperature3 { get; private set; }

    /// <summary>
    /// Gets the fourth set temperature.
    /// </summary>
    public decimal SetTemperature4 { get; private set; }

    /// <summary>
    /// Gets when this parameters was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this parameters was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets whether this parameters is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineParameters"/> class.
    /// </summary>
    /// <param name="machine">The machine this parameters belongs to.</param>
    /// <param name="tankMaxHeating">Tank maximum heating temperature.</param>
    /// <param name="pumpMaxHeating">Pump maximum heating temperature.</param>
    /// <param name="pumpMinHeating">Pump minimum heating temperature.</param>
    /// <param name="pumpDelay">Pump delay in seconds.</param>
    /// <param name="heatingDelay">Heating delay in seconds.</param>
    /// <param name="coolingDelay">Cooling delay in seconds.</param>
    /// <param name="pouringDelay">Pouring delay in seconds.</param>
    /// <param name="absMinTimer">Absolute minimum timer in seconds.</param>
    /// <param name="preHeating">Pre-heating temperature.</param>
    /// <param name="setTemp1">First set temperature.</param>
    /// <param name="setTemp2">Second set temperature.</param>
    /// <param name="setTemp3">Third set temperature.</param>
    /// <param name="setTemp4">Fourth set temperature.</param>
    public MachineParameters(
        Machine machine,
        decimal tankMaxHeating,
        decimal pumpMaxHeating,
        decimal pumpMinHeating,
        int pumpDelay,
        int heatingDelay,
        int coolingDelay,
        int pouringDelay,
        int absMinTimer,
        decimal preHeating,
        decimal setTemp1,
        decimal setTemp2,
        decimal setTemp3,
        decimal setTemp4)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        SetTemperatureParameters(tankMaxHeating, pumpMaxHeating, pumpMinHeating, preHeating, setTemp1, setTemp2, setTemp3, setTemp4);
        SetTimingParameters(pumpDelay, heatingDelay, coolingDelay, pouringDelay, absMinTimer);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineParameters() { }

    /// <summary>
    /// Sets the temperature parameters.
    /// </summary>
    /// <param name="tankMaxHeating">Tank maximum heating temperature.</param>
    /// <param name="pumpMaxHeating">Pump maximum heating temperature.</param>
    /// <param name="pumpMinHeating">Pump minimum heating temperature.</param>
    /// <param name="preHeating">Pre-heating temperature.</param>
    /// <param name="setTemp1">First set temperature.</param>
    /// <param name="setTemp2">Second set temperature.</param>
    /// <param name="setTemp3">Third set temperature.</param>
    /// <param name="setTemp4">Fourth set temperature.</param>
    public void SetTemperatureParameters(
        decimal tankMaxHeating,
        decimal pumpMaxHeating,
        decimal pumpMinHeating,
        decimal preHeating,
        decimal setTemp1,
        decimal setTemp2,
        decimal setTemp3,
        decimal setTemp4)
    {
        ValidateTemperature(tankMaxHeating, nameof(tankMaxHeating), 20, 100);
        ValidateTemperature(pumpMaxHeating, nameof(pumpMaxHeating), 20, 80);
        ValidateTemperature(pumpMinHeating, nameof(pumpMinHeating), 15, 60);
        ValidateTemperature(preHeating, nameof(preHeating), 15, 50);
        ValidateTemperature(setTemp1, nameof(setTemp1), 15, 80);
        ValidateTemperature(setTemp2, nameof(setTemp2), 15, 80);
        ValidateTemperature(setTemp3, nameof(setTemp3), 15, 80);
        ValidateTemperature(setTemp4, nameof(setTemp4), 15, 80);

        if (pumpMinHeating >= pumpMaxHeating)
            throw new ArgumentException("Pump minimum heating must be less than pump maximum heating.");

        TankMaxHeating = tankMaxHeating;
        PumpMaxHeating = pumpMaxHeating;
        PumpMinHeating = pumpMinHeating;
        PreHeatingTemperature = preHeating;
        SetTemperature1 = setTemp1;
        SetTemperature2 = setTemp2;
        SetTemperature3 = setTemp3;
        SetTemperature4 = setTemp4;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the timing parameters.
    /// </summary>
    /// <param name="pumpDelay">Pump delay in seconds.</param>
    /// <param name="heatingDelay">Heating delay in seconds.</param>
    /// <param name="coolingDelay">Cooling delay in seconds.</param>
    /// <param name="pouringDelay">Pouring delay in seconds.</param>
    /// <param name="absMinTimer">Absolute minimum timer in seconds.</param>
    public void SetTimingParameters(
        int pumpDelay,
        int heatingDelay,
        int coolingDelay,
        int pouringDelay,
        int absMinTimer)
    {
        ValidateDelay(pumpDelay, nameof(pumpDelay));
        ValidateDelay(heatingDelay, nameof(heatingDelay));
        ValidateDelay(coolingDelay, nameof(coolingDelay));
        ValidateDelay(pouringDelay, nameof(pouringDelay));
        ValidateTimer(absMinTimer, nameof(absMinTimer));

        PumpDelaySeconds = pumpDelay;
        HeatingDelaySeconds = heatingDelay;
        CoolingDelaySeconds = coolingDelay;
        PouringDelaySeconds = pouringDelay;
        AbsoluteMinTimerSeconds = absMinTimer;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this parameters.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this parameters.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the total cycle time estimate in seconds.
    /// </summary>
    /// <returns>Estimated total cycle time.</returns>
    public int GetEstimatedCycleTimeSeconds()
    {
        return PumpDelaySeconds + HeatingDelaySeconds + CoolingDelaySeconds + PouringDelaySeconds + AbsoluteMinTimerSeconds;
    }

    /// <summary>
    /// Validates if the temperature sequence is logical for chocolate tempering.
    /// </summary>
    /// <returns>True if the temperature sequence is valid.</returns>
    public bool IsValidTemperatureSequence()
    {
        // Check that temperatures follow a logical chocolate tempering sequence
        var temperatures = new[] { SetTemperature1, SetTemperature2, SetTemperature3, SetTemperature4 };
        
        // Should have at least one heating phase and one cooling phase
        var maxTemp = temperatures.Max();
        var minTemp = temperatures.Min();
        
        return maxTemp > minTemp + 5; // At least 5°C difference for effective tempering
    }

    private static void ValidateTemperature(decimal temperature, string parameterName, decimal min, decimal max)
    {
        if (temperature < min || temperature > max)
            throw new ArgumentException($"{parameterName} must be between {min}°C and {max}°C.", parameterName);
    }

    private static void ValidateDelay(int delay, string parameterName)
    {
        if (delay < 0 || delay > 3600) // Max 1 hour delay
            throw new ArgumentException($"{parameterName} must be between 0 and 3600 seconds.", parameterName);
    }

    private static void ValidateTimer(int timer, string parameterName)
    {
        if (timer < 1 || timer > 7200) // Min 1 second, max 2 hours
            throw new ArgumentException($"{parameterName} must be between 1 and 7200 seconds.", parameterName);
    }
}
