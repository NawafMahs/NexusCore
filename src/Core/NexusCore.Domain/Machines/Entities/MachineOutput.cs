using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents an output channel or device of a machine.
/// </summary>
public class MachineOutput : BaseEntity
{
    /// <summary>
    /// Gets or sets the reference to the machine this output belongs to.
    /// </summary>
    public Guid MachineRef { get; set; }

    /// <summary>
    /// Gets or sets the reference to the output type.
    /// </summary>
    public Guid OutputTypeRef { get; set; }

    /// <summary>
    /// Gets or sets the output type.
    /// </summary>
    public OutputType OutputType { get; set; } = default!;

    /// <summary>
    /// Gets or sets the machine this output belongs to.
    /// </summary>
    public Machine Machine { get; set; } = default!;

    /// <summary>
    /// Gets or sets the name of the output.
    /// </summary>
    public string OutputName { get; set; } = default!;

    /// <summary>
    /// Gets or sets the current status of the output (on/off).
    /// </summary>
    public bool CurrentStatus { get; set; }

    /// <summary>
    /// Gets or sets whether this output is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Protected constructor for ORM.
    /// </summary>
    protected MachineOutput() { }

    /// <summary>
    /// Creates a new machine output.
    /// </summary>
    /// <param name="machine">The machine.</param>
    /// <param name="outputType">The output type.</param>
    /// <param name="outputName">The output name.</param>
    public MachineOutput(Machine machine, OutputType outputType, string outputName)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        
        OutputType = outputType ?? throw new ArgumentNullException(nameof(outputType));
        OutputTypeRef = outputType.Id;
        
        OutputName = outputName ?? throw new ArgumentNullException(nameof(outputName));
        
        CurrentStatus = false;
        IsActive = true;
    }

    /// <summary>
    /// Sets the output status.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <returns>Whether the status changed.</returns>
    public bool SetStatus(bool status)
    {
        if (CurrentStatus == status)
            return false;
            
        CurrentStatus = status;
        return true;
    }

    /// <summary>
    /// Activates the output.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates the output.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}