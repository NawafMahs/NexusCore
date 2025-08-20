using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;
using NexusCore.Core.Entities;
using NexusCore.Core.MTI;
using NexusCore.Utilities;

namespace NexusCore.Application.Machines.Commands.RegisterMachine;

/// <summary>
/// معالج أمر تسجيل الآلة.
/// </summary>
public sealed class RegisterMachineCommandHandler : ICommandHandler<RegisterMachineCommand, Result<MachineRegistrationResultDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<RegisterMachineCommandHandler> _logger;

    /// <summary>
    /// يقوم بتهيئة معالج أمر تسجيل الآلة.
    /// </summary>
    /// <param name="context">سياق قاعدة البيانات.</param>
    /// <param name="logger">مسجل الأحداث.</param>
    public RegisterMachineCommandHandler(
        IApplicationDbContext context,
        ILogger<RegisterMachineCommandHandler> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<MachineRegistrationResultDto>> Handle(
        RegisterMachineCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(LogMessages.MachineRegistration.RegistrationStarted, request.MachineId);

            // التحقق من وجود الآلة مسبقاً
            var existingMachine = await _context.MTIMachines
                .FirstOrDefaultAsync(m => m.MachineId == request.MachineId, cancellationToken);

            MTIMachine machine;
            bool isNewMachine = existingMachine == null;

            if (isNewMachine)
            {
                // إنشاء آلة جديدة
                machine = CreateNewMachine(request);
                _context.MTIMachines.Add(machine);
                _logger.LogInformation(LogMessages.MachineRegistration.NewMachineCreated, request.MachineId);
            }
            else
            {
                // تحديث الآلة الموجودة
                machine = UpdateExistingMachine(existingMachine!, request);
                _logger.LogInformation(LogMessages.MachineRegistration.ExistingMachineUpdated, request.MachineId);
            }

            // حفظ التغييرات
            await _context.SaveChangesAsync(cancellationToken);

            var dto = MapToDto(machine);

            _logger.LogInformation(LogMessages.MachineRegistration.RegistrationCompleted, 
                request.MachineId, machine.Id);

            return Result<MachineRegistrationResultDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.MachineRegistration.RegistrationFailed, request.MachineId);
            var error = new Error("Machine.Registration.Failed",
                $"فشل في تسجيل الآلة: {ex.Message}");
            return Result.Failure<MachineRegistrationResultDto>(error);
        }
    }

    /// <summary>
    /// إنشاء آلة جديدة.
    /// </summary>
    private MTIMachine CreateNewMachine(RegisterMachineCommand request)
    {
        var connectionDetails = BuildConnectionDetails(request);
        
        return new MTIMachine
        {
            Id = Guid.NewGuid(),
            MachineId = request.MachineId,
            MachineName = request.MachineName ?? $"آلة {request.MachineId}",
            Description = request.Description ?? "آلة تمبرة الشوكولاتة",
            Location = request.Location,
            ConnectionType = request.ConnectionType,
            ConnectionDetails = connectionDetails,
            Status = MTIMachineStatus.Registered,
            IsActive = true,
            RegisteredAt = DateTime.UtcNow,
            RegisteredBy = request.RegisteredBy ?? "النظام",
            LastConnectedAt = null,
            CreatedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// تحديث الآلة الموجودة.
    /// </summary>
    private MTIMachine UpdateExistingMachine(MTIMachine existingMachine, RegisterMachineCommand request)
    {
        var connectionDetails = BuildConnectionDetails(request);

        existingMachine.MachineName = request.MachineName ?? existingMachine.MachineName;
        existingMachine.Description = request.Description ?? existingMachine.Description;
        existingMachine.Location = request.Location ?? existingMachine.Location;
        existingMachine.ConnectionType = request.ConnectionType;
        existingMachine.ConnectionDetails = connectionDetails;
        existingMachine.IsActive = true;
        existingMachine.LastModifiedAt = DateTime.UtcNow;

        // تحديث معلومات التسجيل إذا تم توفيرها
        if (!string.IsNullOrEmpty(request.RegisteredBy))
        {
            existingMachine.RegisteredBy = request.RegisteredBy;
        }

        return existingMachine;
    }

    /// <summary>
    /// بناء تفاصيل الاتصال.
    /// </summary>
    private string BuildConnectionDetails(RegisterMachineCommand request)
    {
        var details = new List<string>();

        switch (request.ConnectionType)
        {
            case MTIConnectionType.TcpIp:
                if (!string.IsNullOrEmpty(request.Host))
                    details.Add($"المضيف: {request.Host}");
                if (request.Port.HasValue)
                    details.Add($"المنفذ: {request.Port}");
                break;

            case MTIConnectionType.Serial:
                if (!string.IsNullOrEmpty(request.SerialPort))
                    details.Add($"المنفذ التسلسلي: {request.SerialPort}");
                if (request.BaudRate.HasValue)
                    details.Add($"معدل البود: {request.BaudRate}");
                if (request.Parity.HasValue)
                    details.Add($"التماثل: {request.Parity}");
                if (request.StopBits.HasValue)
                    details.Add($"بتات الإيقاف: {request.StopBits}");
                if (request.DataBits.HasValue)
                    details.Add($"بتات البيانات: {request.DataBits}");
                break;

            case MTIConnectionType.Usb:
                if (!string.IsNullOrEmpty(request.SerialPort))
                    details.Add($"منفذ USB: {request.SerialPort}");
                break;
        }

        if (request.TimeoutMs.HasValue)
            details.Add($"المهلة الزمنية: {request.TimeoutMs} مللي ثانية");
        if (request.RetryCount.HasValue)
            details.Add($"عدد المحاولات: {request.RetryCount}");
        if (request.SlaveId.HasValue)
            details.Add($"معرف العبد: {request.SlaveId}");

        return string.Join(" | ", details);
    }

    /// <summary>
    /// تحويل الكيان إلى DTO.
    /// </summary>
    private MachineRegistrationResultDto MapToDto(MTIMachine machine)
    {
        return new MachineRegistrationResultDto
        {
            Id = machine.Id,
            MachineId = machine.MachineId,
            MachineName = machine.MachineName,
            ConnectionType = machine.ConnectionType.ToString(),
            ConnectionDetails = machine.ConnectionDetails,
            Status = machine.Status.ToString(),
            RegisteredAt = machine.RegisteredAt,
            RegisteredBy = machine.RegisteredBy,
            LastConnectedAt = machine.LastConnectedAt,
            IsActive = machine.IsActive
        };
    }
}
