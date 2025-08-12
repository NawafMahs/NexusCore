using NexusCore.Utilities;

namespace NexusCore.Domain.ValuesObject;

// Digital State Value Object
public sealed record DigitalState
{
    public bool IsActive { get; }

    public DigitalState(bool isActive)
    {
        IsActive = isActive;
    }

    public static DigitalState On => new DigitalState(true);
    public static DigitalState Off => new DigitalState(false);

    public override string ToString() => IsActive ? Resources.StatusText.ON : Resources.StatusText.OFF;
}
