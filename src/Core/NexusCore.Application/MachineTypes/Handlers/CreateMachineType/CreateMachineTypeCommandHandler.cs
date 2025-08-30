using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.MachineTypes.Commands.CreateMachineType;
using NexusCore.Application.MachineTypes.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Utilities;

namespace NexusCore.Application.MachineTypes.Handlers.CreateMachineType;

/// <summary>
/// Handler for processing CreateMachineTypeCommand requests.
/// </summary>
internal class CreateMachineTypeCommandHandler : IRequestHandler<CreateMachineTypeCommand, Result<CreateMachineTypeResponse>>
{
    private readonly IMachineTypeWriteOnlyRepository _machineTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateMachineTypeCommandHandler> _logger;

    public CreateMachineTypeCommandHandler(
        IMachineTypeWriteOnlyRepository machineTypeRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateMachineTypeCommandHandler> logger)
    {
        _machineTypeRepository = machineTypeRepository ?? throw new ArgumentNullException(nameof(machineTypeRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<CreateMachineTypeResponse>> Handle(
        CreateMachineTypeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Check if a machine type with the same name already exists
            if (await _machineTypeRepository.ExistsByTypeNameAsync(request.TypeName))
            {
                return Result<CreateMachineTypeResponse>.Error($"A machine type with name '{request.TypeName}' already exists.");
            }

            // Create new machine type using the domain constructor
            var machineType = MachineType.Create(
                request.TypeName,
                request.Description,
                request.Manufacturer,
                request.ModelSeries,
                request.MaxPowerCapacity,
                request.VoltageRange,
                request.FrequencyRange,
                request.Weight,
                request.Dimensions,
                request.SafetyFeatures,
                request.MaintenanceRequirements);

            // Add to repository
            _machineTypeRepository.Add(machineType);
            
            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Machine type '{TypeName}' created successfully", request.TypeName);

            // Return the response
            return Result<CreateMachineTypeResponse>.Success(
                new CreateMachineTypeResponse(machineType.Id), 
                Resources.SuccessMessages.Created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create machine type '{TypeName}'", request.TypeName);
            return Result<CreateMachineTypeResponse>.Error($"Failed to create machine type: {ex.Message}");
        }
    }
}


