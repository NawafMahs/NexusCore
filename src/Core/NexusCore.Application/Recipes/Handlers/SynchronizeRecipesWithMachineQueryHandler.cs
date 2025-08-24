using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Recipes.Commands;
using NexusCore.Application.Recipes.Queries;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Recipes.Handlers;

/// <summary>
/// Handler for synchronizing recipes between NexusCore and a machine.
/// </summary>
public sealed class SynchronizeRecipesWithMachineQueryHandler 
    : IRequestHandler<SynchronizeRecipesWithMachineQuery, Result<SynchronizeRecipesWithMachineResponse>>
{
    private readonly ILogger<SynchronizeRecipesWithMachineQueryHandler> _logger;
    private readonly IMediator _mediator;

    public SynchronizeRecipesWithMachineQueryHandler(
        ILogger<SynchronizeRecipesWithMachineQueryHandler> logger,
        IMediator mediator)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public async Task<Result<SynchronizeRecipesWithMachineResponse>> Handle(
        SynchronizeRecipesWithMachineQuery request, 
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe synchronization for machine {MachineId} initiated by {InitiatedBy}",
                request.MachineId, request.InitiatedBy);

            var response = new SynchronizeRecipesWithMachineResponse
            {
                MachineId = request.MachineId,
                InitiatedBy = request.InitiatedBy,
                InitiatedAt = DateTime.UtcNow
            };

            // First, read recipes from machine
            var readCommand = new ReadRecipesFromMachineCommand
            {
                MachineId = request.MachineId,
                InitiatedBy = request.InitiatedBy,
                TimeoutSeconds = request.TimeoutSeconds,
                IncludeInactive = true // Include inactive recipes for full sync
            };

            var readResult = await _mediator.Send(readCommand, cancellationToken);

            if (!readResult.IsSuccess)
            {
                response.Success = false;
                response.ErrorMessage = readResult.Errors.FirstOrDefault() ?? "Failed to read recipes from machine";
                response.CompletedAt = DateTime.UtcNow;

                _logger.LogError("Failed to read recipes from machine {MachineId}: {ErrorMessage}",
                    request.MachineId, response.ErrorMessage);

                return Result<SynchronizeRecipesWithMachineResponse>.Success(response);
            }

            // Process synchronization results
            response.MachineSerialNumber = readResult.Value.MachineSerialNumber;
            response.MachineRecipes = readResult.Value.Recipes;
            response.MachineRecipesFound = readResult.Value.Recipes.Count;
            response.RecipesInSync = readResult.Value.Recipes.Count(r => r.ExistsInNexusCore);
            response.RecipesOutOfSync = readResult.Value.Recipes.Count(r => !r.ExistsInNexusCore);
            response.Success = true;
            response.CompletedAt = DateTime.UtcNow;

            _logger.LogInformation("Successfully synchronized recipes for machine {MachineSerialNumber}: " +
                "{MachineRecipesFound} found, {RecipesInSync} in sync, {RecipesOutOfSync} out of sync",
                response.MachineSerialNumber, response.MachineRecipesFound, 
                response.RecipesInSync, response.RecipesOutOfSync);

            return Result<SynchronizeRecipesWithMachineResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while synchronizing recipes for machine {MachineId}", request.MachineId);
            return Result<SynchronizeRecipesWithMachineResponse>.Error($"Failed to synchronize recipes: {ex.Message}");
        }
    }
}
