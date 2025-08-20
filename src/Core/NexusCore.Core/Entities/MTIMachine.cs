using NexusCore.Core.Common;
using NexusCore.Core.MTI;

namespace NexusCore.Core.Entities;

/// <summary>
/// كيان آلة MTI للاتصال والتحكم في الآلات.
/// </summary>
public sealed class MTIMachine : AggregateRoot
{
    /// <summary>
    /// معرف الآلة الفريد (مثل ESP32_TEMP_CONTROL_001).
    /// </summary>
    public string MachineId { get; set; } = string.Empty;

    /// <summary>
    /// اسم الآلة.
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// وصف الآلة.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// موقع الآلة.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// نوع الاتصال.
    /// </summary>
    public MTIConnectionType ConnectionType { get; set; }

    /// <summary>
    /// تفاصيل الاتصال (JSON أو نص منسق).
    /// </summary>
    public string ConnectionDetails { get; set; } = string.Empty;

    /// <summary>
    /// حالة الآلة الحالية.
    /// </summary>
    public MTIMachineStatus Status { get; set; }

    /// <summary>
    /// هل الآلة نشطة في النظام.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// تاريخ تسجيل الآلة في النظام.
    /// </summary>
    public DateTime RegisteredAt { get; set; }

    /// <summary>
    /// من قام بتسجيل الآلة.
    /// </summary>
    public string RegisteredBy { get; set; } = string.Empty;

    /// <summary>
    /// تاريخ آخر اتصال ناجح.
    /// </summary>
    public DateTime? LastConnectedAt { get; set; }

    /// <summary>
    /// تاريخ آخر قطع اتصال.
    /// </summary>
    public DateTime? LastDisconnectedAt { get; set; }

    /// <summary>
    /// عدد مرات الاتصال الناجح.
    /// </summary>
    public int ConnectionCount { get; set; }

    /// <summary>
    /// إجمالي وقت التشغيل بالدقائق.
    /// </summary>
    public long TotalUptimeMinutes { get; set; }

    /// <summary>
    /// آخر رسالة خطأ (إن وجدت).
    /// </summary>
    public string? LastErrorMessage { get; set; }

    /// <summary>
    /// تاريخ آخر خطأ.
    /// </summary>
    public DateTime? LastErrorAt { get; set; }

    /// <summary>
    /// إصدار البرنامج الثابت للآلة.
    /// </summary>
    public string? FirmwareVersion { get; set; }

    /// <summary>
    /// معلومات إضافية عن الآلة (JSON).
    /// </summary>
    public string? AdditionalInfo { get; set; }

    /// <summary>
    /// تحديث حالة الاتصال.
    /// </summary>
    /// <param name="status">الحالة الجديدة.</param>
    public void UpdateConnectionStatus(MTIMachineStatus status)
    {
        Status = status;
        LastModifiedAt = DateTime.UtcNow;

        switch (status)
        {
            case MTIMachineStatus.Connected:
                LastConnectedAt = DateTime.UtcNow;
                ConnectionCount++;
                break;
            case MTIMachineStatus.Disconnected:
                LastDisconnectedAt = DateTime.UtcNow;
                break;
        }
    }

    /// <summary>
    /// تسجيل خطأ.
    /// </summary>
    /// <param name="errorMessage">رسالة الخطأ.</param>
    public void LogError(string errorMessage)
    {
        LastErrorMessage = errorMessage;
        LastErrorAt = DateTime.UtcNow;
        Status = MTIMachineStatus.Error;
        LastModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// تحديث معلومات الآلة.
    /// </summary>
    /// <param name="firmwareVersion">إصدار البرنامج الثابت.</param>
    /// <param name="additionalInfo">معلومات إضافية.</param>
    public void UpdateMachineInfo(string? firmwareVersion = null, string? additionalInfo = null)
    {
        if (!string.IsNullOrEmpty(firmwareVersion))
            FirmwareVersion = firmwareVersion;
        
        if (!string.IsNullOrEmpty(additionalInfo))
            AdditionalInfo = additionalInfo;

        LastModifiedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// حالات آلة MTI المختلفة.
/// </summary>
public enum MTIMachineStatus
{
    /// <summary>
    /// مسجلة في النظام ولكن لم تتصل بعد.
    /// </summary>
    Registered = 0,

    /// <summary>
    /// متصلة ونشطة.
    /// </summary>
    Connected = 1,

    /// <summary>
    /// غير متصلة.
    /// </summary>
    Disconnected = 2,

    /// <summary>
    /// في حالة خطأ.
    /// </summary>
    Error = 3,

    /// <summary>
    /// في وضع الصيانة.
    /// </summary>
    Maintenance = 4,

    /// <summary>
    /// متوقفة مؤقتاً.
    /// </summary>
    Offline = 5
}
