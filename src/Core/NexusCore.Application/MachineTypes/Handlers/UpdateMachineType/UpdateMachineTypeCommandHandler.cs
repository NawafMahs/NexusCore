using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.MachineTypes.Commands.UpdateMachineType;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Utilities;

namespace NexusCore.Application.MachineTypes.Handlers.UpdateMachineType;

/// <summary>
/// Handler for processing UpdateMachineTypeCommand requests.
/// </summary>
internal class UpdateMachineTypeCommandHandler : IRequestHandler<UpdateMachineTypeCommand, Result>
{
    private readonly IMachineTypeWriteOnlyRepository _machineTypeRepository;
    private readonly IMachineTypeReadOnlyRepository _machineTypeReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateMachineTypeCommandHandler> _logger;

    public UpdateMachineTypeCommandHandler(
        IMachineTypeWriteOnlyRepository machineTypeRepository,
        IMachineTypeReadOnlyRepository machineTypeReadRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateMachineTypeCommandHandler> logger)
    {
        _machineTypeRepository = machineTypeRepository ?? throw new ArgumentNullException(nameof(machineTypeRepository));
        _machineTypeReadRepository = machineTypeReadRepository ?? throw new ArgumentNullException(nameof(machineTypeReadRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result> Handle(
        UpdateMachineTypeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get the existing machine type
            var machineType = await _machineTypeReadRepository.GetByIdAsync(request.Id);
            if (machineType == null)
            {
                return Result.Error($"Machine type with ID '{request.Id}' not found.");
            }

            // Check if another machine type with the same name already exists
            var existingWithName = await _machineTypeReadRepository.GetByTypeNameAsync(request.TypeName);
            if (existingWithName != null && existingWithName.Id != request.Id)
            {
                return Result.Error($"Another machine type with name '{request.TypeName}' already exists.");
            }

            // Update the machine type properties
            machineType.UpdateDetails(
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

            // Update in repository
            _machineTypeRepository.Update(machineType);
            
            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Machine type '{TypeName}' updated successfully", request.TypeName);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update machine type with ID '{Id}'", request.Id);
            return Result.Error($"Failed to update machine type: {ex.Message}");
        }
    }
}
