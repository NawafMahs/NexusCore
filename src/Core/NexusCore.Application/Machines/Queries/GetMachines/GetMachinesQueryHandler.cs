using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Entities;
using NexusCore.Core.Repositories;
using NexusCore.Core.SharedKernel;
using NexusCore.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace NexusCore.Application.Machines.Queries.GetMachines;

/// <summary>
/// معالج استعلام الحصول على قائمة الآلات.
/// </summary>

//[ExcludeFromCodeCoverage]
//public sealed class GetMachinesQueryHandler : IQueryHandler<GetMachinesQuery, PagedResult<MachineOverviewDto>>
//{
//    private readonly IApplicationDbContext _context;
//    private readonly ILogger<GetMachinesQueryHandler> _logger;
//    private readonly IMachineConnectivityService _connectivityService;

//    /// <summary>
//    /// يقوم بتهيئة معالج استعلام الآلات.
//    /// </summary>
//    /// <param name="context">سياق قاعدة البيانات.</param>
//    /// <param name="logger">مسجل الأحداث.</param>
//    /// <param name="connectivityService">خدمة التحقق من اتصال الآلات.</param>
//    public GetMachinesQueryHandler(
//        IApplicationDbContext context,
//        ILogger<GetMachinesQueryHandler> logger,
//        IMachineConnectivityService connectivityService)
//    {
//        _context = context ?? throw new ArgumentNullException(nameof(context));
//        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//        _connectivityService = connectivityService ?? throw new ArgumentNullException(nameof(connectivityService));
//    }

//    /// <inheritdoc />
//    public async Task<Result<PagedResult<MachineOverviewDto>>> Handle(
//        GetMachinesQuery request,
//        CancellationToken cancellationToken)
//    {
//        try
//        {
//            _logger.LogInformation(LogMessages.Application.QueryStarted, "GetMachines");

//            // بناء الاستعلام الأساسي
//            var query = _context.MTIMachines.AsQueryable();

//            // تطبيق الفلاتر
//            query = ApplyFilters(query, request);

//            // حساب العدد الإجمالي
//            var totalCount = await query.CountAsync(cancellationToken);

//            // تطبيق الترتيب
//            query = ApplyOrdering(query, request);

//            // تطبيق التصفح
//            var machines = await query
//                .Skip((request.PageNumber - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .ToListAsync(cancellationToken);

//            // تحويل إلى DTO مع التحقق من حالة RabbitMQ
//            var machineDtos = new List<MachineOverviewDto>();

//            foreach (var machine in machines)
//            {
//                var dto = await MapToDtoWithConnectivityStatus(machine, cancellationToken);

//                // إظهار الآلات المتصلة فقط (Connectivity-First Policy)
//                if (dto.IsRabbitMQConnected)
//                {
//                    machineDtos.Add(dto);
//                }
//                else
//                {
//                    _logger.LogDebug("Machine {MachineId} excluded from results - not connected", machine.MachineId);
//                }
//            }

//            // إعادة حساب العدد الإجمالي بناءً على الآلات المتصلة فقط
//            var connectedMachinesCount = machineDtos.Count;

//            var result = PagedResult<MachineOverviewDto>.Create(
//                machineDtos,
//                request.PageNumber,
//                request.PageSize,
//                connectedMachinesCount);

//            _logger.LogInformation("Retrieved {ConnectedCount} connected machines via RabbitMQ out of {DatabaseTotal} in database (Page {Page} of {TotalPages})",
//                machineDtos.Count, totalCount, request.PageNumber, result.TotalPages);

//            return Result<PagedResult<MachineOverviewDto>>.Success(result);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, LogMessages.Application.QueryFailed, "GetMachines");
//            return Result<PagedResult<MachineOverviewDto>>.Conflict("Machines.Query.Failed",
//                $"فشل في استرداد قائمة الآلات: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// تطبيق الفلاتر على الاستعلام.
//    /// </summary>
//    private IQueryable<MTIMachine> ApplyFilters(IQueryable<MTIMachine> query, GetMachinesQuery request)
//    {
//        // فلترة حسب الحالة النشطة
//        if (request.IsActive.HasValue)
//        {
//            query = query.Where(m => m.IsActive == request.IsActive.Value);
//        }

//        // فلترة حسب حالة الآلة
//        if (!string.IsNullOrEmpty(request.Status))
//        {
//            if (Enum.TryParse<MTIMachineStatus>(request.Status, true, out var status))
//            {
//                query = query.Where(m => m.Status == status);
//            }
//        }

//        // فلترة حسب نوع الاتصال
//        if (request.ConnectionType.HasValue)
//        {
//            query = query.Where(m => (int)m.ConnectionType == request.ConnectionType.Value);
//        }

//        // فلترة حسب الموقع
//        if (!string.IsNullOrEmpty(request.Location))
//        {
//            query = query.Where(m => m.Location != null && m.Location.Contains(request.Location));
//        }

//        // البحث في اسم الآلة أو معرفها
//        if (!string.IsNullOrEmpty(request.SearchTerm))
//        {
//            var searchTerm = request.SearchTerm.ToLower();
//            query = query.Where(m => 
//                m.MachineId.ToLower().Contains(searchTerm) ||
//                m.MachineName.ToLower().Contains(searchTerm) ||
//                (m.Description != null && m.Description.ToLower().Contains(searchTerm)));
//        }

//        return query;
//    }

//    /// <summary>
//    /// تطبيق الترتيب على الاستعلام.
//    /// </summary>
//    private IQueryable<MTIMachine> ApplyOrdering(IQueryable<MTIMachine> query, GetMachinesQuery request)
//    {
//        return request.OrderBy.ToLower() switch
//        {
//            "machinename" => request.OrderAscending 
//                ? query.OrderBy(m => m.MachineName)
//                : query.OrderByDescending(m => m.MachineName),
            
//            "machineid" => request.OrderAscending 
//                ? query.OrderBy(m => m.MachineId)
//                : query.OrderByDescending(m => m.MachineId),
            
//            "status" => request.OrderAscending 
//                ? query.OrderBy(m => m.Status)
//                : query.OrderByDescending(m => m.Status),
            
//            "registeredat" => request.OrderAscending 
//                ? query.OrderBy(m => m.RegisteredAt)
//                : query.OrderByDescending(m => m.RegisteredAt),
            
//            "lastconnectedat" => request.OrderAscending 
//                ? query.OrderBy(m => m.LastConnectedAt)
//                : query.OrderByDescending(m => m.LastConnectedAt),
            
//            "connectioncount" => request.OrderAscending 
//                ? query.OrderBy(m => m.ConnectionCount)
//                : query.OrderByDescending(m => m.ConnectionCount),
            
//            _ => request.OrderAscending 
//                ? query.OrderBy(m => m.CreatedAt)
//                : query.OrderByDescending(m => m.CreatedAt)
//        };
//    }

//    /// <summary>
//    /// تحويل الكيان إلى DTO مع التحقق من حالة الاتصال.
//    /// </summary>
//    private async Task<MachineOverviewDto> MapToDtoWithConnectivityStatus(MTIMachine machine, CancellationToken cancellationToken)
//    {
//        // التحقق من حالة الاتصال
//        bool isConnected = false;
//        ConnectionStatus connectionStatus = ConnectionStatus.Disconnected;
//        long? lastPingResponseTime = null;

//        try
//        {
//            var connectivityResult = await _connectivityService.GetConnectivityStatusAsync(machine.MachineId, cancellationToken);
//            if (connectivityResult.IsSuccess)
//            {
//                var status = connectivityResult.Value;
//                connectionStatus = status.Status;
//                isConnected = status.IsConnected && connectionStatus == ConnectionStatus.Connected;
//                lastPingResponseTime = status.LastPingResponseTimeMs;

//                // إذا كانت متصلة، قم بـ ping سريع للتحقق من الاستجابة
//                if (isConnected)
//                {
//                    var pingResult = await _connectivityService.PingMachineAsync(machine.MachineId, 2000, cancellationToken);
//                    if (pingResult.IsSuccess && pingResult.Value.IsResponsive)
//                    {
//                        lastPingResponseTime = pingResult.Value.ResponseTimeMs;
//                    }
//                    else
//                    {
//                        // إذا لم تستجب للـ ping، اعتبرها غير متصلة
//                        isConnected = false;
//                        connectionStatus = ConnectionStatus.Error;
//                    }
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//                                _logger.LogWarning(ex, "Error checking connection status for machine: {MachineId}", machine.MachineId);
//            isConnected = false;
//            connectionStatus = ConnectionStatus.Unknown;
//        }

//        return new MachineOverviewDto
//        {
//            Id = machine.Id,
//            MachineId = machine.MachineId,
//            MachineName = machine.MachineName,
//            Description = machine.Description,
//            Location = machine.Location,
//            ConnectionType = machine.ConnectionType.ToString(),
//            ConnectionDetails = machine.ConnectionDetails,
//            Status = machine.Status.ToString(),
//            IsActive = machine.IsActive,
//            RegisteredAt = machine.RegisteredAt,
//            RegisteredBy = machine.RegisteredBy,
//            LastConnectedAt = machine.LastConnectedAt,
//            LastDisconnectedAt = machine.LastDisconnectedAt,
//            ConnectionCount = machine.ConnectionCount,
//            TotalUptimeMinutes = machine.TotalUptimeMinutes,
//            LastErrorMessage = machine.LastErrorMessage,
//            LastErrorAt = machine.LastErrorAt,
//            FirmwareVersion = machine.FirmwareVersion,
//            CreatedAt = machine.CreatedAt,
//            LastModifiedAt = machine.LastModifiedAt,
//            // إضافة معلومات الاتصال
//            IsRabbitMQConnected = isConnected,
//            RabbitMQStatus = connectionStatus.ToString(),
//            LastPingResponseTimeMs = lastPingResponseTime
//        };
//    }
//}
