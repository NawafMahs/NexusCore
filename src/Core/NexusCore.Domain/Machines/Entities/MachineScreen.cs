using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents machine screen and communication settings.
/// </summary>
public class MachineScreen : BaseEntity
{
    /// <summary>
    /// Gets the machine this screen belongs to.
    /// </summary>
    public Machine Machine { get; private set; } = default!;

    /// <summary>
    /// Gets the machine reference.
    /// </summary>
    public Guid MachineRef { get; private set; }

    /// <summary>
    /// Gets the screen brightness (0-100%).
    /// </summary>
    public int Brightness { get; private set; }

    /// <summary>
    /// Gets the screen dim timeout in seconds.
    /// </summary>
    public int DimTimeoutSeconds { get; private set; }

    /// <summary>
    /// Gets the screen off timeout in seconds.
    /// </summary>
    public int OffTimeoutSeconds { get; private set; }

    /// <summary>
    /// Gets the communication port.
    /// </summary>
    public string Port { get; private set; } = default!;

    /// <summary>
    /// Gets the baud rate for communication.
    /// </summary>
    public int BaudRate { get; private set; }

    /// <summary>
    /// Gets the parity setting.
    /// </summary>
    public ParityType Parity { get; private set; }

    /// <summary>
    /// Gets the number of stop bits.
    /// </summary>
    public StopBitsType StopBits { get; private set; }

    /// <summary>
    /// Gets the sending time interval in milliseconds.
    /// </summary>
    public int SendingTimeMs { get; private set; }

    /// <summary>
    /// Gets the warning limit threshold.
    /// </summary>
    public decimal WarningLimit { get; private set; }

    /// <summary>
    /// Gets the error limit threshold.
    /// </summary>
    public decimal ErrorLimit { get; private set; }

    /// <summary>
    /// Gets when this screen settings was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets when this screen settings was last modified.
    /// </summary>
    public DateTime? LastModifiedAt { get; private set; }

    /// <summary>
    /// Gets whether this screen settings is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineScreen"/> class.
    /// </summary>
    /// <param name="machine">The machine this screen belongs to.</param>
    /// <param name="brightness">Screen brightness (0-100%).</param>
    /// <param name="dimTimeout">Screen dim timeout in seconds.</param>
    /// <param name="offTimeout">Screen off timeout in seconds.</param>
    /// <param name="port">Communication port.</param>
    /// <param name="baudRate">Baud rate.</param>
    /// <param name="parity">Parity setting.</param>
    /// <param name="stopBits">Stop bits setting.</param>
    /// <param name="sendingTime">Sending time interval in milliseconds.</param>
    /// <param name="warningLimit">Warning limit threshold.</param>
    /// <param name="errorLimit">Error limit threshold.</param>
    public MachineScreen(
        Machine machine,
        int brightness,
        int dimTimeout,
        int offTimeout,
        string port,
        int baudRate,
        ParityType parity,
        StopBitsType stopBits,
        int sendingTime,
        decimal warningLimit,
        decimal errorLimit)
    {
        Machine = machine ?? throw new ArgumentNullException(nameof(machine));
        MachineRef = machine.Id;
        SetDisplaySettings(brightness, dimTimeout, offTimeout);
        SetCommunicationSettings(port, baudRate, parity, stopBits, sendingTime);
        SetAlarmLimits(warningLimit, errorLimit);

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected MachineScreen() { }

    /// <summary>
    /// Sets the display settings.
    /// </summary>
    /// <param name="brightness">Screen brightness (0-100%).</param>
    /// <param name="dimTimeout">Screen dim timeout in seconds.</param>
    /// <param name="offTimeout">Screen off timeout in seconds.</param>
    public void SetDisplaySettings(int brightness, int dimTimeout, int offTimeout)
    {
        ValidateBrightness(brightness);
        ValidateTimeout(dimTimeout, nameof(dimTimeout));
        ValidateTimeout(offTimeout, nameof(offTimeout));

        if (dimTimeout >= offTimeout)
            throw new ArgumentException("Dim timeout must be less than off timeout.");

        Brightness = brightness;
        DimTimeoutSeconds = dimTimeout;
        OffTimeoutSeconds = offTimeout;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the communication settings.
    /// </summary>
    /// <param name="port">Communication port.</param>
    /// <param name="baudRate">Baud rate.</param>
    /// <param name="parity">Parity setting.</param>
    /// <param name="stopBits">Stop bits setting.</param>
    /// <param name="sendingTime">Sending time interval in milliseconds.</param>
    public void SetCommunicationSettings(
        string port,
        int baudRate,
        ParityType parity,
        StopBitsType stopBits,
        int sendingTime)
    {
        ValidatePort(port);
        ValidateBaudRate(baudRate);
        ValidateSendingTime(sendingTime);

        Port = port.Trim().ToUpperInvariant();
        BaudRate = baudRate;
        Parity = parity;
        StopBits = stopBits;
        SendingTimeMs = sendingTime;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the alarm limits.
    /// </summary>
    /// <param name="warningLimit">Warning limit threshold.</param>
    /// <param name="errorLimit">Error limit threshold.</param>
    public void SetAlarmLimits(decimal warningLimit, decimal errorLimit)
    {
        if (warningLimit < 0 || warningLimit > 100)
            throw new ArgumentException("Warning limit must be between 0 and 100.", nameof(warningLimit));

        if (errorLimit < 0 || errorLimit > 100)
            throw new ArgumentException("Error limit must be between 0 and 100.", nameof(errorLimit));

        if (warningLimit >= errorLimit)
            throw new ArgumentException("Warning limit must be less than error limit.");

        WarningLimit = warningLimit;
        ErrorLimit = errorLimit;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates this screen settings.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this screen settings.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the communication configuration string.
    /// </summary>
    /// <returns>The formatted communication configuration.</returns>
    public string GetCommunicationConfig()
    {
        var parityChar = Parity switch
        {
            ParityType.None => 'N',
            ParityType.Even => 'E',
            ParityType.Odd => 'O',
            _ => 'N'
        };

        var stopBitsValue = StopBits switch
        {
            StopBitsType.One => 1,
            StopBitsType.Two => 2,
            _ => 1
        };

        return $"{Port}:{BaudRate},{parityChar},{stopBitsValue}";
    }

    /// <summary>
    /// Determines the alarm level based on a value.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns>The alarm level.</returns>
    public AlarmLevel GetAlarmLevel(decimal value)
    {
        if (value >= ErrorLimit)
            return AlarmLevel.Error;
        
        if (value >= WarningLimit)
            return AlarmLevel.Warning;
            
        return AlarmLevel.Normal;
    }

    private static void ValidateBrightness(int brightness)
    {
        if (brightness < 0 || brightness > 100)
            throw new ArgumentException("Brightness must be between 0% and 100%.", nameof(brightness));
    }

    private static void ValidateTimeout(int timeout, string parameterName)
    {
        if (timeout < 10 || timeout > 3600) // 10 seconds to 1 hour
            throw new ArgumentException($"{parameterName} must be between 10 and 3600 seconds.", parameterName);
    }

    private static void ValidatePort(string port)
    {
        if (string.IsNullOrWhiteSpace(port))
            throw new ArgumentException("Port cannot be empty.", nameof(port));

        // Common port patterns: COM1, COM2, /dev/ttyUSB0, etc.
        if (!port.StartsWith("COM", StringComparison.OrdinalIgnoreCase) && 
            !port.StartsWith("/dev/", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Port must be a valid serial port (e.g., COM1, /dev/ttyUSB0).", nameof(port));
    }

    private static void ValidateBaudRate(int baudRate)
    {
        var validBaudRates = new[] { 9600, 19200, 38400, 57600, 115200 };
        if (!validBaudRates.Contains(baudRate))
            throw new ArgumentException($"Baud rate must be one of: {string.Join(", ", validBaudRates)}.", nameof(baudRate));
    }

    private static void ValidateSendingTime(int sendingTime)
    {
        if (sendingTime < 100 || sendingTime > 10000) // 100ms to 10 seconds
            throw new ArgumentException("Sending time must be between 100 and 10000 milliseconds.", nameof(sendingTime));
    }
}

/// <summary>
/// Represents parity types for serial communication.
/// </summary>
public enum ParityType
{
    None = 0,
    Even = 1,
    Odd = 2
}

/// <summary>
/// Represents stop bits types for serial communication.
/// </summary>
public enum StopBitsType
{
    One = 1,
    Two = 2
}

/// <summary>
/// Represents alarm levels.
/// </summary>
public enum AlarmLevel
{
    Normal = 0,
    Warning = 1,
    Error = 2
}
