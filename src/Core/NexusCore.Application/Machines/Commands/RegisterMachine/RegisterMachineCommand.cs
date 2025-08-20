using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Core.MTI;

namespace NexusCore.Application.Machines.Commands.RegisterMachine;

/// <summary>
/// أمر تسجيل آلة جديدة في النظام.
/// </summary>
public sealed record RegisterMachineCommand : ICommand<Result<MachineRegistrationResultDto>>
{
    /// <summary>
    /// معرف الآلة الفريد.
    /// </summary>
    public string MachineId { get; init; } = string.Empty;

    /// <summary>
    /// نوع الاتصال.
    /// </summary>
    public MTIConnectionType ConnectionType { get; init; }

    /// <summary>
    /// عنوان المضيف (للاتصال عبر TCP/IP).
    /// </summary>
    public string? Host { get; init; }

    /// <summary>
    /// رقم المنفذ (للاتصال عبر TCP/IP).
    /// </summary>
    public int? Port { get; init; }

    /// <summary>
    /// منفذ التسلسل (للاتصال التسلسلي).
    /// </summary>
    public string? SerialPort { get; init; }

    /// <summary>
    /// معدل البود (للاتصال التسلسلي).
    /// </summary>
    public int? BaudRate { get; init; }

    /// <summary>
    /// نوع التماثل.
    /// </summary>
    public MTIParity? Parity { get; init; }

    /// <summary>
    /// بتات الإيقاف.
    /// </summary>
    public MTIStopBits? StopBits { get; init; }

    /// <summary>
    /// بتات البيانات.
    /// </summary>
    public int? DataBits { get; init; }

    /// <summary>
    /// مهلة الاتصال بالميلي ثانية.
    /// </summary>
    public int? TimeoutMs { get; init; }

    /// <summary>
    /// عدد محاولات إعادة المحاولة.
    /// </summary>
    public int? RetryCount { get; init; }

    /// <summary>
    /// معرف العبد (للاتصال عبر Modbus).
    /// </summary>
    public byte? SlaveId { get; init; }

    /// <summary>
    /// اسم الآلة (اختياري).
    /// </summary>
    public string? MachineName { get; init; }

    /// <summary>
    /// وصف الآلة (اختياري).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// موقع الآلة (اختياري).
    /// </summary>
    public string? Location { get; init; }

    /// <summary>
    /// من قام بتسجيل الآلة.
    /// </summary>
    public string? RegisteredBy { get; init; }
}

/// <summary>
/// Data transfer object representing the result of a successful machine registration.
/// Contains comprehensive information about the newly registered machine including
/// database ID, registration timestamp, and connection details.
/// </summary>
public sealed record MachineRegistrationResultDto
{
    /// <summary>
    /// معرف الآلة في قاعدة البيانات.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// معرف الآلة الفريد.
    /// </summary>
    public string MachineId { get; init; } = string.Empty;

    /// <summary>
    /// اسم الآلة.
    /// </summary>
    public string MachineName { get; init; } = string.Empty;

    /// <summary>
    /// نوع الاتصال.
    /// </summary>
    public string ConnectionType { get; init; } = string.Empty;

    /// <summary>
    /// تفاصيل الاتصال.
    /// </summary>
    public string ConnectionDetails { get; init; } = string.Empty;

    /// <summary>
    /// حالة الآلة.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// تاريخ التسجيل.
    /// </summary>
    public DateTime RegisteredAt { get; init; }

    /// <summary>
    /// من قام بالتسجيل.
    /// </summary>
    public string? RegisteredBy { get; init; }

    /// <summary>
    /// تاريخ آخر اتصال.
    /// </summary>
    public DateTime? LastConnectedAt { get; init; }

    /// <summary>
    /// هل الآلة نشطة.
    /// </summary>
    public bool IsActive { get; init; }
}
