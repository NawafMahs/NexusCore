using NexusCore.Domain.Common;

namespace NexusCore.Domain.Machines.Exceptions;

/// <summary>
/// Exception thrown when a machine operation is invalid for the current state.
/// </summary>
public sealed class InvalidMachineStateException : DomainException
{
    /// <summary>
    /// The machine ID.
    /// </summary>
    public Guid MachineId { get; }

    /// <summary>
    /// The current state of the machine.
    /// </summary>
    public string CurrentState { get; }

    /// <summary>
    /// The attempted operation.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// The valid states for the operation.
    /// </summary>
    public List<string> ValidStates { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidMachineStateException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidMachineStateException(string message)
        : base(message, "MACHINE_INVALID_STATE")
    {
        MachineId = Guid.Empty;
        CurrentState = "Unknown";
        AttemptedOperation = "Unknown";
        ValidStates = new List<string>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidMachineStateException"/> class.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="currentState">The current state.</param>
    /// <param name="attemptedOperation">The attempted operation.</param>
    /// <param name="validStates">The valid states for the operation.</param>
    public InvalidMachineStateException(
        Guid machineId,
        string currentState,
        string attemptedOperation,
        params string[] validStates)
        : base(
            GetMessage(currentState, attemptedOperation, validStates),
            "MACHINE_INVALID_STATE")
    {
        MachineId = machineId;
        CurrentState = currentState ?? throw new ArgumentNullException(nameof(currentState));
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        ValidStates = validStates?.ToList() ?? new List<string>();
        
        WithDetail("MachineId", machineId)
            .WithDetail("CurrentState", currentState)
            .WithDetail("Operation", attemptedOperation);
        
        if (ValidStates.Any())
        {
            WithDetail("ValidStates", string.Join(", ", ValidStates));
        }
    }

    private static string GetMessage(string currentState, string operation, string[] validStates)
    {
        if (validStates?.Any() == true)
        {
            return $"Cannot perform '{operation}' when machine is in '{currentState}' state. " +
                   $"Valid states are: {string.Join(", ", validStates)}.";
        }
        
        return $"Cannot perform '{operation}' when machine is in '{currentState}' state.";
    }
}
