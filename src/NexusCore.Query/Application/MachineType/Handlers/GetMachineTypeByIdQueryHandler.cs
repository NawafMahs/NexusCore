using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.Application.MachineType.Queries;
using NexusCore.Query.QueriesModel.MachineType;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Query.Extensions;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.MachineType.Handlers;

/// <summary>
/// Handler for processing GetMachineTypeByIdQuery requests.
/// </summary>
internal class GetMachineTypeByIdQueryHandler : IRequestHandler<GetMachineTypeByIdQuery, Result<MachineTypeQueryModel>>
{
    private readonly IMachineTypeReadOnlyRepository _repository;

    public GetMachineTypeByIdQueryHandler(IMachineTypeReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<MachineTypeQueryModel>> Handle(
        GetMachineTypeByIdQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var machineType = await _repository.GetAsync(
                predicate: mt => mt.Id == request.Id,
                selector: mt => new MachineTypeQueryModel(
                    mt.Id,
                    mt.TypeName,
                    mt.Description,
                    mt.Manufacturer,
                    mt.ModelSeries,
                    mt.MaxPowerCapacity,
                    mt.VoltageRange,
                    mt.FrequencyRange,
                    mt.Weight,
                    mt.Dimensions,
                    mt.SafetyFeatures,
                    mt.MaintenanceRequirements,
                    mt.IsActive,
                    mt.CreatedAt,
                    mt.UpdatedAt));

            if (machineType == null)
            {
                return Result<MachineTypeQueryModel>.Error($"Machine type with ID '{request.Id}' not found.");
            }

            return Result<MachineTypeQueryModel>.Success(machineType, Resources.SuccessMessages.Retrieved);
        }
        catch (Exception ex)
        {
            return Result<MachineTypeQueryModel>.Error($"Failed to retrieve machine type: {ex.Message}");
        }
    }
}
