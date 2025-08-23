using MediatR;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Queries.GetMachines;

/// <summary>
/// Query to get a list of registered machines.
/// استعلام للحصول على قائمة الآلات المسجلة.
/// </summary>
public sealed class GetMachinesQuery : IRequest<Result<PaginatedList<object>>>
{
    /// <summary>
    /// Gets or sets the page number.
    /// رقم الصفحة.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// حجم الصفحة.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets the search term.
    /// مصطلح البحث.
    /// </summary>
    public string? SearchTerm { get; set; }
}
//    /// <summary>
//    /// رقم الصفحة (يبدأ من 1).
//    /// </summary>
//    public int PageNumber { get; init; } = 1;

//    /// <summary>
//    /// حجم الصفحة.
//    /// </summary>
//    public int PageSize { get; init; } = 20;

//    /// <summary>
//    /// فلترة حسب الحالة النشطة (null = جميع الآلات).
//    /// </summary>
//    public bool? IsActive { get; init; }

//    /// <summary>
//    /// فلترة حسب حالة الآلة.
//    /// </summary>
//    public string? Status { get; init; }

//    /// <summary>
//    /// البحث في اسم الآلة أو معرفها.
//    /// </summary>
//    public string? SearchTerm { get; init; }

//    /// <summary>
//    /// فلترة حسب نوع الاتصال.
//    /// </summary>
//    public int? ConnectionType { get; init; }

//    /// <summary>
//    /// فلترة حسب الموقع.
//    /// </summary>
//    public string? Location { get; init; }

//    /// <summary>
//    /// ترتيب النتائج (CreatedAt, MachineName, LastConnectedAt).
//    /// </summary>
//    public string OrderBy { get; init; } = "CreatedAt";

//    /// <summary>
//    /// اتجاه الترتيب (true = تصاعدي، false = تنازلي).
//    /// </summary>
//    public bool OrderAscending { get; init; } = false;
//}

///// <summary>
///// Data transfer object for machine overview information displayed in lists and dashboards.
///// Contains essential machine details including connectivity status and operational metrics.
///// </summary>
//public sealed record MachineOverviewDto
//{
//    /// <summary>
//    /// معرف الآلة في قاعدة البيانات.
//    /// </summary>
//    public Guid Id { get; init; }

//    /// <summary>
//    /// معرف الآلة الفريد.
//    /// </summary>
//    public string MachineId { get; init; } = string.Empty;

//    /// <summary>
//    /// اسم الآلة.
//    /// </summary>
//    public string MachineName { get; init; } = string.Empty;

//    /// <summary>
//    /// وصف الآلة.
//    /// </summary>
//    public string? Description { get; init; }

//    /// <summary>
//    /// موقع الآلة.
//    /// </summary>
//    public string? Location { get; init; }

//    /// <summary>
//    /// نوع الاتصال.
//    /// </summary>
//    public string ConnectionType { get; init; } = string.Empty;

//    /// <summary>
//    /// تفاصيل الاتصال.
//    /// </summary>
//    public string ConnectionDetails { get; init; } = string.Empty;

//    /// <summary>
//    /// حالة الآلة.
//    /// </summary>
//    public string Status { get; init; } = string.Empty;

//    /// <summary>
//    /// هل الآلة نشطة.
//    /// </summary>
//    public bool IsActive { get; init; }

//    /// <summary>
//    /// تاريخ التسجيل.
//    /// </summary>
//    public DateTime RegisteredAt { get; init; }

//    /// <summary>
//    /// من قام بالتسجيل.
//    /// </summary>
//    public string RegisteredBy { get; init; } = string.Empty;

//    /// <summary>
//    /// تاريخ آخر اتصال.
//    /// </summary>
//    public DateTime? LastConnectedAt { get; init; }

//    /// <summary>
//    /// تاريخ آخر قطع اتصال.
//    /// </summary>
//    public DateTime? LastDisconnectedAt { get; init; }

//    /// <summary>
//    /// عدد مرات الاتصال.
//    /// </summary>
//    public int ConnectionCount { get; init; }

//    /// <summary>
//    /// إجمالي وقت التشغيل بالدقائق.
//    /// </summary>
//    public long TotalUptimeMinutes { get; init; }

//    /// <summary>
//    /// آخر رسالة خطأ.
//    /// </summary>
//    public string? LastErrorMessage { get; init; }

//    /// <summary>
//    /// تاريخ آخر خطأ.
//    /// </summary>
//    public DateTime? LastErrorAt { get; init; }

//    /// <summary>
//    /// إصدار البرنامج الثابت.
//    /// </summary>
//    public string? FirmwareVersion { get; init; }

//    /// <summary>
//    /// تاريخ الإنشاء.
//    /// </summary>
//    public DateTime CreatedAt { get; init; }

//    /// <summary>
//    /// تاريخ آخر تعديل.
//    /// </summary>
//    public DateTime LastModifiedAt { get; init; }

//    /// <summary>
//    /// هل الآلة متصلة عبر RabbitMQ حالياً.
//    /// </summary>
//    public bool IsRabbitMQConnected { get; init; }

//    /// <summary>
//    /// حالة اتصال RabbitMQ.
//    /// </summary>
//    public string RabbitMQStatus { get; init; } = string.Empty;

//    /// <summary>
//    /// وقت استجابة آخر ping بالميلي ثانية.
//    /// </summary>
//    public long? LastPingResponseTimeMs { get; init; }
//}
