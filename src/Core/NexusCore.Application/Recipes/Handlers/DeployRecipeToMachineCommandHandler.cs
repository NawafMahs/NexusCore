using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Recipes.Commands;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Domain.Recipes.Events;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Domain.Recipes.IntegrationEvents;
using NexusCore.Messaging.RabbitMQ.Abstractions;

namespace NexusCore.Application.Recipes.Handlers;

/// <summary>
/// Handler for deploying recipes to machines via RabbitMQ messaging.
/// </summary>
public sealed class DeployRecipeToMachineCommandHandler 
    : IRequestHandler<DeployRecipeToMachineCommand, Result<DeployRecipeToMachineResponse>>
{
    private readonly ILogger<DeployRecipeToMachineCommandHandler> _logger;
    private readonly IRecipeReadOnlyRepository _recipeRepository;
    private readonly IMachineReadOnlyRepository _machineRepository;
    private readonly IEventBus _eventBus;
    private readonly IDomainEventPublisher _domainEventPublisher;

    public DeployRecipeToMachineCommandHandler(
        ILogger<DeployRecipeToMachineCommandHandler> logger,
        IRecipeReadOnlyRepository recipeRepository,
        IMachineReadOnlyRepository machineRepository,
        IEventBus eventBus,
        IDomainEventPublisher domainEventPublisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _recipeRepository = recipeRepository ?? throw new ArgumentNullException(nameof(recipeRepository));
        _machineRepository = machineRepository ?? throw new ArgumentNullException(nameof(machineRepository));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _domainEventPublisher = domainEventPublisher ?? throw new ArgumentNullException(nameof(domainEventPublisher));
    }

    public async Task<Result<DeployRecipeToMachineResponse>> Handle(
        DeployRecipeToMachineCommand request, 
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe deployment: Recipe {RecipeId} to Machine {MachineId} initiated by {InitiatedBy}",
                request.RecipeId, request.MachineId, request.InitiatedBy);

            var response = new DeployRecipeToMachineResponse
            {
                RecipeId = request.RecipeId,
                MachineId = request.MachineId,
                InitiatedBy = request.InitiatedBy,
                InitiatedAt = DateTime.UtcNow,
                Notes = request.Notes,
                WasForceDeployment = request.ForceDeployment,
                CorrelationId = Guid.NewGuid().ToString()
            };

            // Step 1: Validate recipe exists and is approved
            var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId);
            if (recipe == null)
            {
                _logger.LogWarning("Recipe {RecipeId} not found", request.RecipeId);
                return Result<DeployRecipeToMachineResponse>.Error("Recipe not found");
            }

            if (!recipe.IsApproved)
            {
                _logger.LogWarning("Recipe {RecipeId} is not approved for deployment", request.RecipeId);
                return Result<DeployRecipeToMachineResponse>.Error("Recipe is not approved for deployment");
            }

            if (!recipe.IsActive)
            {
                _logger.LogWarning("Recipe {RecipeId} is not active", request.RecipeId);
                return Result<DeployRecipeToMachineResponse>.Error("Recipe is not active");
            }

            response.RecipeCode = recipe.Code;
            response.RecipeName = recipe.Name;

            // Step 2: Validate machine exists and is active
            var machine = await _machineRepository.GetByIdAsync(request.MachineId);
            if (machine == null)
            {
                _logger.LogWarning("Machine {MachineId} not found", request.MachineId);
                return Result<DeployRecipeToMachineResponse>.Error("Machine not found");
            }

            if (!machine.IsActive)
            {
                _logger.LogWarning("Machine {MachineId} is not active", request.MachineId);
                return Result<DeployRecipeToMachineResponse>.Error("Machine is not active");
            }

            response.MachineSerialNumber = machine.SerialNumber;

            // Step 3: Publish domain event for deployment initiation
            var deploymentInitiatedEvent = new RecipeDeploymentToMachineInitiatedEvent(
                request.RecipeId,
                recipe.Code,
                recipe.Name,
                request.MachineId,
                machine.SerialNumber,
                request.InitiatedBy,
                request.ForceDeployment,
                request.ActivateAfterDeployment);

            await _domainEventPublisher.PublishAsync(deploymentInitiatedEvent, cancellationToken);

            // Step 4: Deploy recipe to machine via RabbitMQ
            var deploymentResult = await DeployRecipeToMachineAsync(
                recipe,
                machine,
                response.CorrelationId,
                request.ForceDeployment,
                request.ActivateAfterDeployment,
                request.TimeoutSeconds,
                cancellationToken);

            // Step 5: Process deployment result
            response.Success = deploymentResult.Success;
            response.MachineResponse = deploymentResult.MachineResponse;
            response.RecipeActivated = deploymentResult.RecipeActivated;
            response.CompletedAt = DateTime.UtcNow;

            if (!deploymentResult.Success)
            {
                response.ErrorMessage = deploymentResult.ErrorMessage;
                
                // Publish failure event
                var deploymentFailedEvent = new RecipeDeploymentToMachineFailedEvent(
                    request.RecipeId,
                    recipe.Code,
                    request.MachineId,
                    machine.SerialNumber,
                    deploymentResult.ErrorMessage ?? "Unknown error",
                    request.InitiatedBy);

                await _domainEventPublisher.PublishAsync(deploymentFailedEvent, cancellationToken);

                _logger.LogError("Recipe deployment failed: {ErrorMessage}", deploymentResult.ErrorMessage);
                return Result<DeployRecipeToMachineResponse>.Error(deploymentResult.ErrorMessage ?? "Deployment failed");
            }

            // Step 6: Publish success event
            var deploymentCompletedEvent = new RecipeDeploymentToMachineCompletedEvent(
                request.RecipeId,
                recipe.Code,
                recipe.Name,
                request.MachineId,
                machine.SerialNumber,
                request.InitiatedBy,
                deploymentResult.RecipeActivated,
                response.DeploymentTimeMs);

            await _domainEventPublisher.PublishAsync(deploymentCompletedEvent, cancellationToken);

            _logger.LogInformation("Successfully deployed recipe {RecipeCode} to machine {MachineSerialNumber} in {DeploymentTimeMs}ms",
                recipe.Code, machine.SerialNumber, response.DeploymentTimeMs);

            return Result<DeployRecipeToMachineResponse>.Success(response);
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "Timeout occurred while deploying recipe {RecipeId} to machine {MachineId}", 
                request.RecipeId, request.MachineId);
            return Result<DeployRecipeToMachineResponse>.Error("Operation timed out while deploying recipe to machine");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deploying recipe {RecipeId} to machine {MachineId}",
                request.RecipeId, request.MachineId);
            return Result<DeployRecipeToMachineResponse>.Error($"Failed to deploy recipe to machine: {ex.Message}");
        }
    }

    /// <summary>
    /// Deploys the recipe to the machine via RabbitMQ messaging.
    /// </summary>
    private async Task<MachineDeploymentResult> DeployRecipeToMachineAsync(
        Domain.Recipes.Entities.Recipe recipe,
        Domain.Machines.Entities.Machine machine,
        string correlationId,
        bool forceDeployment,
        bool activateAfterDeployment,
        int timeoutSeconds,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Deploying recipe {RecipeCode} to machine {MachineSerialNumber} with correlation ID {CorrelationId}",
            recipe.Code, machine.SerialNumber, correlationId);

        // Create deployment message
        var deploymentMessage = new
        {
            CorrelationId = correlationId,
            Recipe = new
            {
                Id = recipe.Id.ToString(),
                Name = recipe.Name,
                Code = recipe.Code,
                Description = recipe.Description,
                TankTemperature = recipe.TankTemperature,
                FountainTemperature = recipe.FountainTemperature,
                HeatingGoal = recipe.HeatingTemperature,
                CoolingGoal = recipe.CoolingTemperature,
                PouringGoal = recipe.PouringTemperature,
                MixerSpeed = recipe.MixerSpeed,
                VibrationIntensity = recipe.VibrationIntensity,
                IsActive = recipe.IsActive,
                Version = recipe.Version.ToString(),
                CreatedAt = recipe.CreatedAt
            },
            DeploymentOptions = new
            {
                ForceDeployment = forceDeployment,
                ActivateAfterDeployment = activateAfterDeployment
            },
            MachineInfo = new
            {
                SerialNumber = machine.SerialNumber,
                Name = machine.Name,
                BranchAddress = machine.Branch?.Address ?? "Unknown Location"
            },
            RequestedAt = DateTime.UtcNow,
            RequestedBy = "NexusCore.Dashboard"
        };

        // Set up response handler
        var deploymentCompleted = new TaskCompletionSource<MachineDeploymentResult>();
        
        // Subscribe to machine deployment responses
        await _eventBus.SubscribeAsync<MachineRecipeDeploymentResponseIntegrationEvent>(async (responseEvent) =>
        {
            if (responseEvent.CorrelationId == correlationId)
            {
                try
                {
                    var result = new MachineDeploymentResult
                    {
                        Success = responseEvent.Success,
                        ErrorMessage = responseEvent.ErrorMessage,
                        MachineResponse = responseEvent.MachineResponse,
                        RecipeActivated = responseEvent.RecipeActivated
                    };

                    deploymentCompleted.SetResult(result);

                    _logger.LogDebug("Received deployment response from machine {MachineSerialNumber}: Success={Success}",
                        machine.SerialNumber, responseEvent.Success);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing deployment response from machine {MachineSerialNumber}",
                        machine.SerialNumber);
                    deploymentCompleted.SetException(ex);
                }
            }
        }, cancellationToken);

        // Publish deployment request to machine
        var deploymentEvent = new MachineRecipeDeploymentRequestIntegrationEvent(
            machine.SerialNumber,
            correlationId,
            deploymentMessage);

        await _eventBus.PublishIntegrationEventAsync(deploymentEvent, cancellationToken);

        // Wait for response with timeout
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            return await deploymentCompleted.Task.WaitAsync(timeoutCts.Token);
        }
        catch (OperationCanceledException) when (timeoutCts.Token.IsCancellationRequested)
        {
            _logger.LogWarning("Timeout waiting for deployment response from machine {MachineSerialNumber}",
                machine.SerialNumber);
            throw new TimeoutException($"Timeout waiting for deployment response from machine {machine.SerialNumber}");
        }
    }
}

/// <summary>
/// Result of machine deployment operation.
/// </summary>
public sealed class MachineDeploymentResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? MachineResponse { get; set; }
    public bool RecipeActivated { get; set; }
}


