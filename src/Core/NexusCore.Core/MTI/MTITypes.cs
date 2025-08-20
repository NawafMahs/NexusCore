namespace NexusCore.Core.MTI;

/// <summary>
/// MTI connection types.
/// </summary>
public enum MTIConnectionType
{
    /// <summary>
    /// TCP/IP connection.
    /// </summary>
    TcpIp = 0,

    /// <summary>
    /// Serial connection.
    /// </summary>
    Serial = 1,

    /// <summary>
    /// USB connection.
    /// </summary>
    Usb = 2
}

/// <summary>
/// MTI data types.
/// </summary>
public enum MTIDataType
{
    /// <summary>
    /// Boolean/bit value.
    /// </summary>
    Bool = 0,

    /// <summary>
    /// 16-bit signed integer.
    /// </summary>
    Int16 = 1,

    /// <summary>
    /// 16-bit unsigned integer.
    /// </summary>
    UInt16 = 2,

    /// <summary>
    /// 32-bit signed integer.
    /// </summary>
    Int32 = 3,

    /// <summary>
    /// 32-bit unsigned integer.
    /// </summary>
    UInt32 = 4,

    /// <summary>
    /// 32-bit floating point.
    /// </summary>
    Float = 5,

    /// <summary>
    /// 64-bit floating point.
    /// </summary>
    Double = 6,

    /// <summary>
    /// String value.
    /// </summary>
    String = 7
}

/// <summary>
/// MTI parity settings.
/// </summary>
public enum MTIParity
{
    /// <summary>
    /// No parity.
    /// </summary>
    None = 0,

    /// <summary>
    /// Even parity.
    /// </summary>
    Even = 1,

    /// <summary>
    /// Odd parity.
    /// </summary>
    Odd = 2
}

/// <summary>
/// MTI stop bits settings.
/// </summary>
public enum MTIStopBits
{
    /// <summary>
    /// One stop bit.
    /// </summary>
    One = 1,

    /// <summary>
    /// Two stop bits.
    /// </summary>
    Two = 2
}

/// <summary>
/// MTI connection status.
/// </summary>
public enum MTIConnectionStatus
{
    /// <summary>
    /// Disconnected.
    /// </summary>
    Disconnected = 0,

    /// <summary>
    /// Connecting.
    /// </summary>
    Connecting = 1,

    /// <summary>
    /// Connected.
    /// </summary>
    Connected = 2,

    /// <summary>
    /// Connection error.
    /// </summary>
    Error = 3
}
