using NexusCore.Core.Common;
using NexusCore.Core.MTI;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// واجهة للتحقق من صحة اتصالات RabbitMQ مع الآلات.
/// </summary>
public interface IRabbitMQConnectionValidator
{
    /// <summary>
    /// التحقق من إمكانية الاتصال بآلة عبر RabbitMQ.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="connectionType">نوع الاتصال.</param>
    /// <param name="connectionParameters">معاملات الاتصال.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة التحقق من الاتصال.</returns>
    Task<Result<MachineConnectionResult>> ValidateConnectionAsync(
        string machineId,
        MTIConnectionType connectionType,
        MachineConnectionParameters connectionParameters,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// التحقق من حالة الاتصال الحالية لآلة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>حالة الاتصال الحالية.</returns>
    Task<Result<MachineConnectionStatus>> GetConnectionStatusAsync(
        string machineId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// إرسال أمر ping لآلة للتحقق من استجابتها.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="timeoutMs">مهلة الانتظار بالميلي ثانية.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة اختبار الاستجابة.</returns>
    Task<Result<PingResult>> PingMachineAsync(
        string machineId,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// إنهاء الاتصال مع آلة.
    /// </summary>
    /// <param name="machineId">معرف الآلة.</param>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>نتيجة قطع الاتصال.</returns>
    Task<Result> DisconnectMachineAsync(
        string machineId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// الحصول على قائمة بجميع الآلات المتصلة حالياً.
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>قائمة الآلات المتصلة.</returns>
    Task<Result<IEnumerable<string>>> GetConnectedMachinesAsync(
        CancellationToken cancellationToken = default);
}

/// <summary>
/// معاملات الاتصال بالآلة.
/// </summary>
public sealed record MachineConnectionParameters
{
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
}

/// <summary>
/// نتيجة اختبار الاتصال بالآلة.
/// </summary>
public sealed record MachineConnectionResult
{
    /// <summary>
    /// هل تم الاتصال بنجاح.
    /// </summary>
    public bool IsConnected { get; init; }

    /// <summary>
    /// معرف الآلة.
    /// </summary>
    public string MachineId { get; init; } = string.Empty;

    /// <summary>
    /// نوع الاتصال المستخدم.
    /// </summary>
    public MTIConnectionType ConnectionType { get; init; }

    /// <summary>
    /// وقت الاستجابة بالميلي ثانية.
    /// </summary>
    public long ResponseTimeMs { get; init; }

    /// <summary>
    /// تاريخ ووقت الاتصال.
    /// </summary>
    public DateTime ConnectedAt { get; init; }

    /// <summary>
    /// معلومات إضافية عن الاتصال.
    /// </summary>
    public string? AdditionalInfo { get; init; }

    /// <summary>
    /// رسالة الخطأ في حالة فشل الاتصال.
    /// </summary>
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// حالة اتصال الآلة.
/// </summary>
public enum MachineConnectionStatus
{
    /// <summary>
    /// غير متصلة.
    /// </summary>
    Disconnected = 0,

    /// <summary>
    /// متصلة ونشطة.
    /// </summary>
    Connected = 1,

    /// <summary>
    /// في حالة اتصال.
    /// </summary>
    Connecting = 2,

    /// <summary>
    /// في حالة قطع اتصال.
    /// </summary>
    Disconnecting = 3,

    /// <summary>
    /// خطأ في الاتصال.
    /// </summary>
    Error = 4,

    /// <summary>
    /// غير معروفة.
    /// </summary>
    Unknown = 5
}

/// <summary>
/// نتيجة اختبار ping للآلة.
/// </summary>
public sealed record PingResult
{
    /// <summary>
    /// هل استجابت الآلة.
    /// </summary>
    public bool IsResponsive { get; init; }

    /// <summary>
    /// وقت الاستجابة بالميلي ثانية.
    /// </summary>
    public long ResponseTimeMs { get; init; }

    /// <summary>
    /// تاريخ ووقت الاختبار.
    /// </summary>
    public DateTime TestedAt { get; init; }

    /// <summary>
    /// رسالة الاستجابة من الآلة.
    /// </summary>
    public string? ResponseMessage { get; init; }

    /// <summary>
    /// رسالة الخطأ في حالة عدم الاستجابة.
    /// </summary>
    public string? ErrorMessage { get; init; }
}
