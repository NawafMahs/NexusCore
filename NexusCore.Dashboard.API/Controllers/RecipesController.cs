using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusCore.Application.Recipes.Commands.CreateRecipe;
using NexusCore.Application.Recipes.Commands.SendRecipeToMachine;
using NexusCore.Application.Recipes.Queries.GetRecipes;
using NexusCore.Core.Common;
using NexusCore.Core.Repositories;
using NexusCore.Infrastructure.Messaging.RabbitMQ;
using NexusCore.Utilities;
using RecipeDtoApp = NexusCore.Application.Recipes.Queries.GetRecipes.RecipeDto;
using RecipeDtoInfra = NexusCore.Infrastructure.Messaging.RabbitMQ.RecipeDto;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// Controller for managing chocolate tempering recipes using CQRS pattern.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RecipesController> _logger;
    private readonly IRabbitMQConnectionValidator _connectionValidator;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipesController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="connectionValidator">The RabbitMQ connection validator.</param>
    public RecipesController(
        IMediator mediator,
        ILogger<RecipesController> logger,
        IRabbitMQConnectionValidator connectionValidator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _connectionValidator = connectionValidator ?? throw new ArgumentNullException(nameof(connectionValidator));
    }

    /// <summary>
    /// Gets recipes with optional filtering and pagination.
    /// </summary>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The page size.</param>
    /// <param name="includeInactive">Whether to include inactive recipes.</param>
    /// <param name="searchTerm">Search term for filtering by name or code.</param>
    /// <param name="onlyApproved">Whether to include only approved recipes.</param>
    /// <param name="machineId">Machine ID to filter recipes by compatibility.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated list of recipes.</returns>
    [HttpGet]
    public async Task<ActionResult<PagedResult<RecipeDtoApp>>> GetRecipes(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool includeInactive = false,
        [FromQuery] string? searchTerm = null,
        [FromQuery] bool onlyApproved = false,
        [FromQuery] Guid? machineId = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetRecipesQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IncludeInactive = includeInactive,
            SearchTerm = searchTerm,
            OnlyApproved = onlyApproved,
            MachineId = machineId
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
            return Ok(result.Value);

        return HandleError<PagedResult<RecipeDtoApp>>(result.Error);
    }

    /// <summary>
    /// Creates a new chocolate tempering recipe.
    /// </summary>
    /// <param name="command">The create recipe command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ID of the created recipe.</returns>
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateRecipe(
        [FromBody] CreateRecipeCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetRecipe), new { id = result.Value }, result.Value);

        return HandleError<Guid>(result.Error);
    }

    /// <summary>
    /// Gets a specific recipe by ID.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipe details.</returns>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecipeDtoApp>> GetRecipe(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        // Create a query to get the specific recipe by ID
        var query = new GetRecipesQuery
        {
            PageNumber = 1,
            PageSize = 100, // Get enough recipes to find the one we want
            IncludeInactive = true // Include inactive recipes for individual recipe lookup
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            var recipe = result.Value.Items.FirstOrDefault(r => r.Id == id);
            return recipe != null ? Ok(recipe) : NotFound($"Recipe with ID {id} not found.");
        }

        return HandleError<RecipeDtoApp>(result.Error);
    }

    /// <summary>
    /// Gets recipes compatible with a specific machine.
    /// Requires active RabbitMQ connection with the machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated list of recipes compatible with the machine.</returns>
    [HttpGet("machine/{machineId}")]
    public async Task<ActionResult<PagedResult<RecipeDtoApp>>> GetRecipesByMachine(
        string machineId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(LogMessages.RecipeManagement.RecipeRequestForMachine, machineId);

            // التحقق من اتصال RabbitMQ أولاً
            var connectionStatus = await _connectionValidator.GetConnectionStatusAsync(machineId, cancellationToken);

            if (!connectionStatus.IsSuccess)
            {
                _logger.LogWarning(LogMessages.RecipeManagement.MachineConnectionCheckFailed,
                    machineId, connectionStatus.Error.Message);

                return StatusCode(500, new
                {
                    Error = "Connection.Status.Check.Failed",
                    Message = $"فشل في التحقق من حالة اتصال الآلة '{machineId}'.",
                    Details = connectionStatus.Error.Message,
                    MachineId = machineId,
                    Timestamp = DateTime.UtcNow
                });
            }

            if (connectionStatus.Value != MachineConnectionStatus.Connected)
            {
                _logger.LogWarning(LogMessages.RecipeManagement.MachineNotConnected,
                    machineId, connectionStatus.Value);

                return BadRequest(new
                {
                    Error = "Machine.Not.Connected",
                    Message = $"الآلة '{machineId}' غير متصلة عبر RabbitMQ. يجب أن تكون الآلة متصلة لعرض الوصفات المتوافقة معها.",
                    MachineId = machineId,
                    CurrentStatus = connectionStatus.Value.ToString(),
                    RequiredStatus = MachineConnectionStatus.Connected.ToString(),
                    Timestamp = DateTime.UtcNow
                });
            }

            _logger.LogInformation(LogMessages.RecipeManagement.MachineConnectionVerified, machineId);

            var query = new GetRecipesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IncludeInactive = false, // Only active recipes
                OnlyApproved = true, // Only approved recipes
                // In a real implementation, you would filter by machine compatibility
                // For now, we return all active and approved recipes
                SearchTerm = null
            };

            var result = await _mediator.Send(query, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(LogMessages.RecipeManagement.RecipesRetrievedForConnectedMachine,
                    result.Value.Items.Count(), machineId);
                return Ok(result.Value);
            }

            return HandleError<PagedResult<RecipeDtoApp>>(result.Error);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RecipeManagement.RecipeRetrievalForMachineFailed, machineId);
            return StatusCode(500, new
            {
                Error = "Internal.Server.Error",
                Message = "حدث خطأ داخلي أثناء الحصول على وصفات الآلة.",
                MachineId = machineId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Test endpoint to send a sample recipe to a machine via RabbitMQ.
    /// Requires active RabbitMQ connection with the machine.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success message.</returns>
    [HttpPost("test-send-to-machine/{machineId}")]
    public async Task<ActionResult<object>> TestSendRecipeToMachine(
        string machineId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(LogMessages.RecipeManagement.TestRecipeRequest, machineId);

            // التحقق من اتصال RabbitMQ أولاً
            var connectionValidation = await ValidateRabbitMQConnectionForRecipe(machineId, cancellationToken);
            if (connectionValidation != null)
            {
                return connectionValidation; // إرجاع خطأ الاتصال
            }

            // Get the RabbitMQ service from DI
            var rabbitMQService = HttpContext.RequestServices
                .GetRequiredService<NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQMachineService>();

            // Create a sample recipe
            var sampleRecipe = new
            {
                Id = Guid.NewGuid(),
                Name = "Test Dark Chocolate Tempering",
                Code = "TEST_DARK_001",
                TankTemperature = 50m,
                FountainTemperature = 32m,
                MixerSpeed = 75m,
                HeatingGoal = 50m,
                CoolingGoal = 27m,
                PouringGoal = 32m,
                EstimatedCycleTimeMinutes = 45
            };

            // Send recipe to machine via RabbitMQ
            await rabbitMQService.SendRecipeToMachineAsync(
                machineId,
                sampleRecipe,
                "dashboard-test@nexuscore.com");

            _logger.LogInformation(LogMessages.RecipeManagement.TestRecipeSent, machineId);

            return Ok(new {
                message = $"تم إرسال الوصفة التجريبية بنجاح للآلة '{machineId}' عبر RabbitMQ.",
                recipe = sampleRecipe,
                machineId = machineId,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RecipeManagement.TestRecipeSendingFailed, machineId);
            return StatusCode(500, new
            {
                Error = "Recipe.Send.Failed",
                Message = $"فشل في إرسال الوصفة التجريبية للآلة '{machineId}'.",
                Details = ex.Message,
                MachineId = machineId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Sends a recipe to a machine.
    /// Requires active RabbitMQ connection with the machine.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="request">The send request containing who initiated it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Success response.</returns>
    [HttpPost("{id:guid}/send-to-machine/{machineId}")]
    public async Task<ActionResult> SendRecipeToMachine(
        Guid id,
        string machineId,
        [FromBody] SendRecipeRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(LogMessages.RecipeManagement.RecipeSendRequest,
                id, machineId, request.InitiatedBy);

            // التحقق من اتصال RabbitMQ أولاً
            var connectionValidation = await ValidateRabbitMQConnectionForRecipe(machineId, cancellationToken);
            if (connectionValidation != null)
            {
                return connectionValidation; // إرجاع خطأ الاتصال
            }

            var command = new SendRecipeToMachineCommand
            {
                RecipeId = id,
                MachineId = machineId,
                InitiatedBy = request.InitiatedBy
            };

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(LogMessages.RecipeManagement.RecipeSentSuccessfully, id, machineId);
                return Ok(new
                {
                    Message = $"تم إرسال الوصفة للآلة '{machineId}' بنجاح عبر RabbitMQ.",
                    RecipeId = id,
                    MachineId = machineId,
                    InitiatedBy = request.InitiatedBy,
                    Timestamp = DateTime.UtcNow
                });
            }

            _logger.LogWarning(LogMessages.RecipeManagement.RecipeSendingWarning,
                id, machineId, result.Error.Message);

            return HandleError(result.Error);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RecipeManagement.RecipeSendingError, id, machineId);
            return StatusCode(500, new
            {
                Error = "Recipe.Send.Error",
                Message = "حدث خطأ داخلي أثناء إرسال الوصفة للآلة.",
                RecipeId = id,
                MachineId = machineId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Handles error results and converts them to appropriate HTTP responses.
    /// </summary>
    /// <param name="error">The error to handle.</param>
    /// <returns>An appropriate HTTP response.</returns>
    private ActionResult HandleError(Error error)
    {
        return error.Code switch
        {
            "Error.Validation" => BadRequest(new { Error = error.Message }),
            "Error.NotFound" => NotFound(new { Error = error.Message }),
            "Error.Conflict" => Conflict(new { Error = error.Message }),
            "Error.Unauthorized" => Unauthorized(new { Error = error.Message }),
            "Error.Forbidden" => Forbid(error.Message),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { Error = error.Message })
        };
    }

    /// <summary>
    /// Handles error results and converts them to appropriate HTTP responses for generic types.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="error">The error to handle.</param>
    /// <returns>An appropriate HTTP response.</returns>
    private ActionResult<T> HandleError<T>(Error error)
    {
        return error.Code switch
        {
            "Error.Validation" => BadRequest(new { Error = error.Message }),
            "Error.NotFound" => NotFound(new { Error = error.Message }),
            "Error.Conflict" => Conflict(new { Error = error.Message }),
            "Error.Unauthorized" => Unauthorized(new { Error = error.Message }),
            "Error.Forbidden" => Forbid(error.Message),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { Error = error.Message })
        };
    }

    /// <summary>
    /// Validates RabbitMQ connection for recipe operations.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Error response if validation fails, null if successful.</returns>
    private async Task<ActionResult?> ValidateRabbitMQConnectionForRecipe(
        string machineId,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug(LogMessages.RecipeManagement.RabbitMQConnectionCheck, machineId);

            // التحقق من حالة الاتصال
            var connectionStatus = await _connectionValidator.GetConnectionStatusAsync(machineId, cancellationToken);

            if (!connectionStatus.IsSuccess)
            {
                _logger.LogWarning("❌ فشل في التحقق من حالة اتصال الآلة: {MachineId} - {Error}",
                    machineId, connectionStatus.Error.Message);

                return StatusCode(500, new
                {
                    Error = "Connection.Status.Check.Failed",
                    Message = $"فشل في التحقق من حالة اتصال الآلة '{machineId}' قبل إرسال الوصفة.",
                    Details = connectionStatus.Error.Message,
                    MachineId = machineId,
                    Timestamp = DateTime.UtcNow
                });
            }

            if (connectionStatus.Value != MachineConnectionStatus.Connected)
            {
                _logger.LogWarning(LogMessages.RecipeManagement.MachineNotConnected,
                    machineId, connectionStatus.Value);

                return BadRequest(new
                {
                    Error = "Machine.Not.Connected.Recipe.Blocked",
                    Message = $"لا يمكن إرسال الوصفة للآلة '{machineId}' لأنها غير متصلة عبر RabbitMQ. يجب أن تكون الآلة متصلة ونشطة لاستقبال الوصفات.",
                    MachineId = machineId,
                    CurrentStatus = connectionStatus.Value.ToString(),
                    RequiredStatus = MachineConnectionStatus.Connected.ToString(),
                    Recommendation = "تأكد من أن الآلة متصلة عبر RabbitMQ باستخدام endpoint /api/mti/connect",
                    Timestamp = DateTime.UtcNow
                });
            }

            // اختبار ping للتأكد من الاستجابة
            var pingResult = await _connectionValidator.PingMachineAsync(machineId, 3000, cancellationToken);

            if (!pingResult.IsSuccess)
            {
                _logger.LogWarning(LogMessages.RecipeManagement.MachinePingFailed,
                    machineId, pingResult.Error.Message);

                return StatusCode(500, new
                {
                    Error = "Machine.Ping.Failed",
                    Message = $"فشل في التحقق من استجابة الآلة '{machineId}' قبل إرسال الوصفة.",
                    Details = pingResult.Error.Message,
                    MachineId = machineId,
                    Timestamp = DateTime.UtcNow
                });
            }

            if (!pingResult.Value.IsResponsive)
            {
                _logger.LogWarning(LogMessages.RecipeManagement.MachineNotResponding,
                    machineId, pingResult.Value.ErrorMessage);

                return BadRequest(new
                {
                    Error = "Machine.Not.Responsive",
                    Message = $"الآلة '{machineId}' متصلة عبر RabbitMQ لكنها لا تستجيب للأوامر. لا يمكن إرسال الوصفة.",
                    MachineId = machineId,
                    ResponseTime = pingResult.Value.ResponseTimeMs,
                    ErrorDetails = pingResult.Value.ErrorMessage,
                    Recommendation = "تحقق من حالة الآلة الفعلية أو أعد تشغيل الاتصال",
                    Timestamp = DateTime.UtcNow
                });
            }

            _logger.LogDebug(LogMessages.RecipeManagement.RabbitMQConnectionVerified,
                machineId, pingResult.Value.ResponseTimeMs);

            return null; // لا توجد أخطاء
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.RecipeManagement.RabbitMQConnectionCheckFailed, machineId);
            return StatusCode(500, new
            {
                Error = "RabbitMQ.Validation.Error",
                Message = $"حدث خطأ أثناء التحقق من اتصال RabbitMQ مع الآلة '{machineId}'.",
                Details = ex.Message,
                MachineId = machineId,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}

/// <summary>
/// Request model for sending a recipe to a machine.
/// </summary>
public sealed record SendRecipeRequest
{
    /// <summary>
    /// Gets who initiated the request.
    /// </summary>
    public string InitiatedBy { get; init; } = string.Empty;
}
