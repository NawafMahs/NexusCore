using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents machine I/O mapping configuration for ModBus communication.
/// </summary>
public class MachineMapping : BaseEntity
{
    /// <summary>
    /// Gets the machine this mapping belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the mapping name/identifier.
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Gets the ModBus address.
    /// </summary>
    public int Address { get; private set; }

    /// <summary>
    /// Gets whether this is a read operation.
    /// </summary>
    public bool IsRead { get; private set; }

    /// <summary>
    /// Gets the bit number for digital I/O.
    /// </summary>
    public int? BitNumber { get; private set; }

    /// <summary>
    /// Gets the data type for this mapping.
    /// </summary>
    public MappingDataType DataType { get; private set; }

    /// <summary>
    /// Gets the scaling factor for analog values.
    /// </summary>
    public decimal? ScalingFactor { get; private set; }

    /// <summary>
    /// Gets the offset for analog values.
    /// </summary>
    public decimal? Offset { get; private set; }

    /// <summary>
    /// Gets the unit of measurement.
    /// </summary>
    public string? Unit { get; private set; }

    /// <summary>
    /// Gets the description of this mapping.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets when this mapping was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this mapping was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets whether this mapping is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineMapping"/> class.
    /// </summary>
    /// <param name="machine">The machine this mapping belongs to.</param>
    /// <param name="name">The mapping name.</param>
    /// <param name="address">The ModBus address.</param>
    /// <param name="isRead">Whether this is a read operation.</param>
    /// <param name="dataType">The data type.</param>
    /// <param name="bitNumber">The bit number for digital I/O.</param>
    public MachineMapping(
        Machine machine,
        string name,
        int address,
        bool isRead,
        MappingDataType dataType,
        int? bitNumber = null)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        SetName(name);
        SetAddress(address);
        IsRead = isRead;
        DataType = dataType;
        SetBitNumber(bitNumber);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineMapping() { }

    /// <summary>
    /// Sets the mapping name.
    /// </summary>
    /// <param name="name">The mapping name.</param>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Mapping name cannot be empty.", nameof(name));

        Name = name.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the ModBus address.
    /// </summary>
    /// <param name="address">The ModBus address.</param>
    public void SetAddress(int address)
    {
        if (address < 0 || address > 65535)
            throw new ArgumentException("ModBus address must be between 0 and 65535.", nameof(address));

        Address = address;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the bit number for digital I/O.
    /// </summary>
    /// <param name="bitNumber">The bit number.</param>
    public void SetBitNumber(int? bitNumber)
    {
        if (bitNumber.HasValue && (bitNumber.Value < 0 || bitNumber.Value > 15))
            throw new ArgumentException("Bit number must be between 0 and 15.", nameof(bitNumber));

        BitNumber = bitNumber;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the scaling parameters for analog values.
    /// </summary>
    /// <param name="scalingFactor">The scaling factor.</param>
    /// <param name="offset">The offset value.</param>
    /// <param name="unit">The unit of measurement.</param>
    public void SetScaling(decimal? scalingFactor, decimal? offset, string? unit)
    {
        if (scalingFactor.HasValue && scalingFactor.Value <= 0)
            throw new ArgumentException("Scaling factor must be greater than 0.", nameof(scalingFactor));

        ScalingFactor = scalingFactor;
        Offset = offset;
        Unit = unit?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the description.
    /// </summary>
    /// <param name="description">The description.</param>
    public void SetDescription(string? description)
    {
        Description = description?.Trim();
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this mapping.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this mapping.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Converts a raw ModBus value to the scaled value.
    /// </summary>
    /// <param name="rawValue">The raw ModBus value.</param>
    /// <returns>The scaled value.</returns>
    public decimal ConvertFromRaw(int rawValue)
    {
        decimal value = rawValue;
        
        if (ScalingFactor.HasValue)
            value *= ScalingFactor.Value;
            
        if (Offset.HasValue)
            value += Offset.Value;
            
        return value;
    }

    /// <summary>
    /// Converts a scaled value to the raw ModBus value.
    /// </summary>
    /// <param name="scaledValue">The scaled value.</param>
    /// <returns>The raw ModBus value.</returns>
    public int ConvertToRaw(decimal scaledValue)
    {
        decimal value = scaledValue;
        
        if (Offset.HasValue)
            value -= Offset.Value;
            
        if (ScalingFactor.HasValue)
            value /= ScalingFactor.Value;
            
        return (int)Math.Round(value);
    }

    /// <summary>
    /// Gets the full address string for ModBus communication.
    /// </summary>
    /// <returns>The formatted address string.</returns>
    public string GetFullAddress()
    {
        var operation = IsRead ? "R" : "W";
        var typePrefix = DataType switch
        {
            MappingDataType.Coil => "0",
            MappingDataType.DiscreteInput => "1",
            MappingDataType.InputRegister => "3",
            MappingDataType.HoldingRegister => "4",
            _ => "4"
        };

        var address = $"{operation}{typePrefix}{Address:D5}";
        
        if (BitNumber.HasValue)
            address += $".{BitNumber.Value}";
            
        return address;
    }
}

/// <summary>
/// Represents the data type for ModBus mapping.
/// </summary>
public enum MappingDataType
{
    /// <summary>
    /// Coil (read/write bit).
    /// </summary>
    Coil = 0,

    /// <summary>
    /// Discrete input (read-only bit).
    /// </summary>
    DiscreteInput = 1,

    /// <summary>
    /// Input register (read-only 16-bit).
    /// </summary>
    InputRegister = 3,

    /// <summary>
    /// Holding register (read/write 16-bit).
    /// </summary>
    HoldingRegister = 4
}
