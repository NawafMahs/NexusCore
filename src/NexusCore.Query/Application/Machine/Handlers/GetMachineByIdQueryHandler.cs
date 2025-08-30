using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Query.Application.Machine.Queries;
using NexusCore.Query.Projections;
using NexusCore.Query.QueriesModel.Machine;
using NexusCore.Utilities;

namespace NexusCore.Query.Application.Machine.Handlers;

/// <summary>
/// Handler for processing GetMachineByIdQuery requests.
/// </summary>
internal class GetMachineByIdQueryHandler : IRequestHandler<GetMachineByIdQuery, Result<MachineQueryModel>>
{
    private readonly IMachineReadOnlyRepository _repository;

    public GetMachineByIdQueryHandler(IMachineReadOnlyRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Result<MachineQueryModel>> Handle(GetMachineByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var machine = await _repository.GetAsync(
                predicate: m => m.Id == request.Id,
                selector: MachineProjection.ToQueryModel());

            if (machine == null)
            {
                return Result<MachineQueryModel>.NotFound($"Machine with ID {request.Id} not found.");
            }

            return Result<MachineQueryModel>.Success(machine, Resources.SuccessMessages.Retrieved);
        }
        catch (Exception ex)
        {
            return Result<MachineQueryModel>.Error($"Error retrieving machine: {ex.Message}");
        }
    }
}

