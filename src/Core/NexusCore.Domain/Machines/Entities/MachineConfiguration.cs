using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents machine configuration parameters for chocolate tempering control.
/// </summary>
public class MachineConfiguration : BaseEntity
{
    /// <summary>
    /// Gets the machine this configuration belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the configuration name/identifier.
    /// </summary>
    public string Name { get; private set; } = default!;

    // === PID CONTROL PARAMETERS ===
    /// <summary>
    /// Gets the maximum output value.
    /// </summary>
    public decimal MaxOutput { get; private set; }

    /// <summary>
    /// Gets the minimum output value.
    /// </summary>
    public decimal MinOutput { get; private set; }

    /// <summary>
    /// Gets the heating output percentage.
    /// </summary>
    public decimal HeatingOutput { get; private set; }

    /// <summary>
    /// Gets the first cooling output percentage.
    /// </summary>
    public decimal FirstCoolingOutput { get; private set; }

    /// <summary>
    /// Gets the second cooling output percentage.
    /// </summary>
    public decimal SecondCoolingOutput { get; private set; }

    /// <summary>
    /// Gets the proportional gain (Kp) for PID control.
    /// </summary>
    public decimal ProportionalGain { get; private set; }

    /// <summary>
    /// Gets the integral gain (Ki) for PID control.
    /// </summary>
    public decimal IntegralGain { get; private set; }

    /// <summary>
    /// Gets the derivative gain (Kd) for PID control.
    /// </summary>
    public decimal DerivativeGain { get; private set; }

    /// <summary>
    /// Gets the loop gain (Kl) for PID control.
    /// </summary>
    public decimal LoopGain { get; private set; }

    /// <summary>
    /// Gets the low neutral zone setting.
    /// </summary>
    public decimal LowNeutralZone { get; private set; }

    // === MOTOR CONTROL ===
    /// <summary>
    /// Gets the first motor current setting.
    /// </summary>
    public decimal FirstMotorCurrent { get; private set; }

    /// <summary>
    /// Gets the second motor current setting.
    /// </summary>
    public decimal SecondMotorCurrent { get; private set; }

    /// <summary>
    /// Gets the first cooling threshold.
    /// </summary>
    public decimal FirstCoolingThreshold { get; private set; }

    /// <summary>
    /// Gets the heating congestion range error.
    /// </summary>
    public decimal HeatingCongestionRangeError { get; private set; }

    /// <summary>
    /// Gets when this configuration was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this configuration was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets whether this configuration is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineConfiguration"/> class.
    /// </summary>
    /// <param name="machine">The machine this configuration belongs to.</param>
    /// <param name="name">The configuration name.</param>
    /// <param name="maxOutput">Maximum output value.</param>
    /// <param name="minOutput">Minimum output value.</param>
    /// <param name="heatingOutput">Heating output percentage.</param>
    /// <param name="firstCoolingOutput">First cooling output percentage.</param>
    /// <param name="secondCoolingOutput">Second cooling output percentage.</param>
    /// <param name="kp">Proportional gain.</param>
    /// <param name="ki">Integral gain.</param>
    /// <param name="kd">Derivative gain.</param>
    /// <param name="kl">Loop gain.</param>
    /// <param name="lowNeutralZone">Low neutral zone.</param>
    /// <param name="firstMotorCurrent">First motor current.</param>
    /// <param name="secondMotorCurrent">Second motor current.</param>
    /// <param name="firstCoolingThreshold">First cooling threshold.</param>
    /// <param name="heatingCongestionRangeError">Heating congestion range error.</param>
    public MachineConfiguration(
        Machine machine,
        string name,
        decimal maxOutput,
        decimal minOutput,
        decimal heatingOutput,
        decimal firstCoolingOutput,
        decimal secondCoolingOutput,
        decimal kp,
        decimal ki,
        decimal kd,
        decimal kl,
        decimal lowNeutralZone,
        decimal firstMotorCurrent,
        decimal secondMotorCurrent,
        decimal firstCoolingThreshold,
        decimal heatingCongestionRangeError)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        SetName(name);
        SetControlParameters(maxOutput, minOutput, heatingOutput, firstCoolingOutput, secondCoolingOutput);
        SetPidParameters(kp, ki, kd, kl, lowNeutralZone);
        SetMotorParameters(firstMotorCurrent, secondMotorCurrent, firstCoolingThreshold, heatingCongestionRangeError);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineConfiguration() { }

    /// <summary>
    /// Sets the configuration name.
    /// </summary>
    /// <param name="name">The configuration name.</param>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Configuration name cannot be empty.", nameof(name));

        Name = name.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the control parameters.
    /// </summary>
    /// <param name="maxOutput">Maximum output value.</param>
    /// <param name="minOutput">Minimum output value.</param>
    /// <param name="heatingOutput">Heating output percentage.</param>
    /// <param name="firstCoolingOutput">First cooling output percentage.</param>
    /// <param name="secondCoolingOutput">Second cooling output percentage.</param>
    public void SetControlParameters(
        decimal maxOutput,
        decimal minOutput,
        decimal heatingOutput,
        decimal firstCoolingOutput,
        decimal secondCoolingOutput)
    {
        ValidateOutputRange(maxOutput, nameof(maxOutput));
        ValidateOutputRange(minOutput, nameof(minOutput));
        ValidatePercentage(heatingOutput, nameof(heatingOutput));
        ValidatePercentage(firstCoolingOutput, nameof(firstCoolingOutput));
        ValidatePercentage(secondCoolingOutput, nameof(secondCoolingOutput));

        if (minOutput >= maxOutput)
            throw new ArgumentException("Minimum output must be less than maximum output.");

        MaxOutput = maxOutput;
        MinOutput = minOutput;
        HeatingOutput = heatingOutput;
        FirstCoolingOutput = firstCoolingOutput;
        SecondCoolingOutput = secondCoolingOutput;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the PID control parameters.
    /// </summary>
    /// <param name="kp">Proportional gain.</param>
    /// <param name="ki">Integral gain.</param>
    /// <param name="kd">Derivative gain.</param>
    /// <param name="kl">Loop gain.</param>
    /// <param name="lowNeutralZone">Low neutral zone.</param>
    public void SetPidParameters(decimal kp, decimal ki, decimal kd, decimal kl, decimal lowNeutralZone)
    {
        ValidatePidGain(kp, nameof(kp));
        ValidatePidGain(ki, nameof(ki));
        ValidatePidGain(kd, nameof(kd));
        ValidatePidGain(kl, nameof(kl));

        if (lowNeutralZone < 0 || lowNeutralZone > 10)
            throw new ArgumentException("Low neutral zone must be between 0 and 10.", nameof(lowNeutralZone));

        ProportionalGain = kp;
        IntegralGain = ki;
        DerivativeGain = kd;
        LoopGain = kl;
        LowNeutralZone = lowNeutralZone;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the motor control parameters.
    /// </summary>
    /// <param name="firstMotorCurrent">First motor current.</param>
    /// <param name="secondMotorCurrent">Second motor current.</param>
    /// <param name="firstCoolingThreshold">First cooling threshold.</param>
    /// <param name="heatingCongestionRangeError">Heating congestion range error.</param>
    public void SetMotorParameters(
        decimal firstMotorCurrent,
        decimal secondMotorCurrent,
        decimal firstCoolingThreshold,
        decimal heatingCongestionRangeError)
    {
        ValidateMotorCurrent(firstMotorCurrent, nameof(firstMotorCurrent));
        ValidateMotorCurrent(secondMotorCurrent, nameof(secondMotorCurrent));

        if (firstCoolingThreshold < 0 || firstCoolingThreshold > 100)
            throw new ArgumentException("First cooling threshold must be between 0 and 100.", nameof(firstCoolingThreshold));

        if (heatingCongestionRangeError < 0 || heatingCongestionRangeError > 50)
            throw new ArgumentException("Heating congestion range error must be between 0 and 50.", nameof(heatingCongestionRangeError));

        FirstMotorCurrent = firstMotorCurrent;
        SecondMotorCurrent = secondMotorCurrent;
        FirstCoolingThreshold = firstCoolingThreshold;
        HeatingCongestionRangeError = heatingCongestionRangeError;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this configuration.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this configuration.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    private static void ValidateOutputRange(decimal value, string parameterName)
    {
        if (value < -100 || value > 100)
            throw new ArgumentException($"{parameterName} must be between -100 and 100.", parameterName);
    }

    private static void ValidatePercentage(decimal value, string parameterName)
    {
        if (value < 0 || value > 100)
            throw new ArgumentException($"{parameterName} must be between 0% and 100%.", parameterName);
    }

    private static void ValidatePidGain(decimal value, string parameterName)
    {
        if (value < 0 || value > 1000)
            throw new ArgumentException($"{parameterName} must be between 0 and 1000.", parameterName);
    }

    private static void ValidateMotorCurrent(decimal value, string parameterName)
    {
        if (value < 0 || value > 50)
            throw new ArgumentException($"{parameterName} must be between 0 and 50 amps.", parameterName);
    }
}
