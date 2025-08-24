using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusCore.Dashboard.API.Models.Recipe;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Infrastructure.Data;
using NexusCore.Messaging.RabbitMQ;
using ApiRecipeDto = NexusCore.Dashboard.API.Models.Recipe.RecipeDto;

namespace NexusCore.Dashboard.API.Controllers;

/// <summary>
/// Controller for managing chocolate tempering recipes.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RecipeController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly MachineMessagingService _messagingService;
    private readonly ILogger<RecipeController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecipeController"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    /// <param name="messagingService">The messaging service.</param>
    /// <param name="logger">The logger.</param>
    public RecipeController(
        ApplicationDbContext dbContext,
        MachineMessagingService messagingService,
        ILogger<RecipeController> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _messagingService = messagingService ?? throw new ArgumentNullException(nameof(messagingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets all recipes.
    /// </summary>
    /// <param name="includeInactive">Whether to include inactive recipes.</param>
    /// <returns>A list of recipes.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ApiRecipeDto>>> GetRecipes([FromQuery] bool includeInactive = false)
    {
        try
        {
            var query = _dbContext.Recipes
                .Include(r => r.Steps)
                .AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            var recipes = await query
                .OrderBy(r => r.Name)
                .ToListAsync();

            var recipeDtos = recipes.Select(MapToDto).ToList();

            _logger.LogInformation("Retrieved {Count} recipes", recipeDtos.Count);
            return Ok(recipeDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipes");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving recipes.");
        }
    }

    /// <summary>
    /// Gets a specific recipe by ID.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <returns>The recipe details.</returns>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiRecipeDto>> GetRecipe(Guid id)
    {
        try
        {
            var recipe = await _dbContext.Recipes
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            var recipeDto = MapToDto(recipe);
            _logger.LogInformation("Retrieved recipe {RecipeId} - {RecipeName}", id, recipe.Name);
            return Ok(recipeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipe {RecipeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the recipe.");
        }
    }

    /// <summary>
    /// Gets recipes by machine ID.
    /// </summary>
    /// <param name="machineId">The machine ID.</param>
    /// <returns>A list of recipes compatible with the machine.</returns>
    [HttpGet("machine/{machineId}")]
    public async Task<ActionResult<IEnumerable<ApiRecipeDto>>> GetRecipesByMachine(string machineId)
    {
        try
        {
            // Find the machine
            var machine = await _dbContext.Machines
                .FirstOrDefaultAsync(m => m.SerialNumber == machineId);

            if (machine == null)
            {
                return NotFound($"Machine with ID {machineId} not found.");
            }

            // Get recipes for this machine
            var recipes = await _dbContext.Recipes
                .Include(r => r.Steps)
                .Where(r => r.IsActive && r.IsApproved)
                .Where(r => r.Machines.Contains(machine))
                .OrderBy(r => r.Name)
                .ToListAsync();

            var recipeDtos = recipes.Select(MapToDto).ToList();

            _logger.LogInformation("Retrieved {Count} recipes for machine {MachineId}", recipeDtos.Count, machineId);
            return Ok(recipeDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipes for machine {MachineId}", machineId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving recipes for the machine.");
        }
    }

    /// <summary>
    /// Creates a new recipe.
    /// </summary>
    /// <param name="createRecipeDto">The recipe creation data.</param>
    /// <returns>The created recipe.</returns>
    [HttpPost]
    public async Task<ActionResult<ApiRecipeDto>> CreateRecipe([FromBody] CreateRecipeDto createRecipeDto)
    {
        try
        {
            // Check if recipe code already exists
            var existingRecipe = await _dbContext.Recipes
                .FirstOrDefaultAsync(r => r.Code == createRecipeDto.Code);

            if (existingRecipe != null)
            {
                return Conflict($"Recipe with code '{createRecipeDto.Code}' already exists.");
            }

            // Create new recipe
            var recipe = new Recipe(
                createRecipeDto.Name,
                createRecipeDto.Code,
                createRecipeDto.TankTemperature,
                createRecipeDto.FountainTemperature,
                createRecipeDto.MixerSpeed,
                createRecipeDto.FountainEnabled,
                createRecipeDto.MoldHeaterTemperature,
                createRecipeDto.VibrationIntensity,
                createRecipeDto.VibrationHeaterTemperature,
                createRecipeDto.PedalEnabled,
                createRecipeDto.PedalOnTimerSeconds,
                createRecipeDto.PedalPiggyRotation,
                createRecipeDto.HeatingGoal,
                createRecipeDto.CoolingGoal,
                createRecipeDto.PouringGoal);

            if (!string.IsNullOrEmpty(createRecipeDto.Description))
            {
                recipe.SetDescription(createRecipeDto.Description);
            }

            if (createRecipeDto.EstimatedCycleTimeMinutes > 0)
            {
                recipe.SetEstimatedCycleTime(createRecipeDto.EstimatedCycleTimeMinutes);
            }

            _dbContext.Recipes.Add(recipe);
            await _dbContext.SaveChangesAsync();

            var recipeDto = MapToDto(recipe);

            _logger.LogInformation("Created new recipe {RecipeId} - {RecipeName}", recipe.Id, recipe.Name);
            return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating recipe");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the recipe.");
        }
    }

    /// <summary>
    /// Updates an existing recipe.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <param name="updateRecipeDto">The recipe update data.</param>
    /// <returns>The updated recipe.</returns>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiRecipeDto>> UpdateRecipe(Guid id, [FromBody] CreateRecipeDto updateRecipeDto)
    {
        try
        {
            var recipe = await _dbContext.Recipes
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            // Check if code is being changed and if it conflicts
            if (recipe.Code != updateRecipeDto.Code)
            {
                var existingRecipe = await _dbContext.Recipes
                    .FirstOrDefaultAsync(r => r.Code == updateRecipeDto.Code && r.Id != id);

                if (existingRecipe != null)
                {
                    return Conflict($"Recipe with code '{updateRecipeDto.Code}' already exists.");
                }

                recipe.SetCode(updateRecipeDto.Code);
            }

            // Update recipe properties
            recipe.SetName(updateRecipeDto.Name);
            recipe.SetDescription(updateRecipeDto.Description);
            recipe.SetChocolateTemperingParameters(
                updateRecipeDto.TankTemperature,
                updateRecipeDto.FountainTemperature,
                updateRecipeDto.MixerSpeed,
                updateRecipeDto.FountainEnabled,
                updateRecipeDto.MoldHeaterTemperature,
                updateRecipeDto.VibrationIntensity,
                updateRecipeDto.VibrationHeaterTemperature,
                updateRecipeDto.PedalEnabled,
                updateRecipeDto.PedalOnTimerSeconds,
                updateRecipeDto.PedalPiggyRotation,
                updateRecipeDto.HeatingGoal,
                updateRecipeDto.CoolingGoal,
                updateRecipeDto.PouringGoal);

            if (updateRecipeDto.EstimatedCycleTimeMinutes > 0)
            {
                recipe.SetEstimatedCycleTime(updateRecipeDto.EstimatedCycleTimeMinutes);
            }

            await _dbContext.SaveChangesAsync();

            var recipeDto = MapToDto(recipe);

            _logger.LogInformation("Updated recipe {RecipeId} - {RecipeName}", recipe.Id, recipe.Name);
            return Ok(recipeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating recipe {RecipeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the recipe.");
        }
    }

    /// <summary>
    /// Deletes a recipe.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteRecipe(Guid id)
    {
        try
        {
            var recipe = await _dbContext.Recipes
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            // Check if recipe is currently in use
            var machinesUsingRecipe = await _dbContext.Machines
                .Where(m => m.CurrentRecipe != null && m.CurrentRecipe.Id == id)
                .CountAsync();

            if (machinesUsingRecipe > 0)
            {
                return BadRequest($"Cannot delete recipe. It is currently in use by {machinesUsingRecipe} machine(s).");
            }

            _dbContext.Recipes.Remove(recipe);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Deleted recipe {RecipeId} - {RecipeName}", recipe.Id, recipe.Name);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting recipe {RecipeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the recipe.");
        }
    }

    /// <summary>
    /// Approves a recipe for production use.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <param name="approvedBy">Who is approving the recipe.</param>
    /// <returns>The approved recipe.</returns>
    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<ApiRecipeDto>> ApproveRecipe(Guid id, [FromBody] string approvedBy)
    {
        try
        {
            var recipe = await _dbContext.Recipes
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            if (string.IsNullOrWhiteSpace(approvedBy))
            {
                return BadRequest("ApprovedBy is required.");
            }

            recipe.Approve(approvedBy);
            await _dbContext.SaveChangesAsync();

            var recipeDto = MapToDto(recipe);

            _logger.LogInformation("Approved recipe {RecipeId} - {RecipeName} by {ApprovedBy}", recipe.Id, recipe.Name, approvedBy);
            return Ok(recipeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving recipe {RecipeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while approving the recipe.");
        }
    }

    /// <summary>
    /// Sends a recipe to a machine.
    /// </summary>
    /// <param name="id">The recipe ID.</param>
    /// <param name="machineId">The machine ID.</param>
    /// <param name="initiatedBy">Who is sending the recipe.</param>
    /// <returns>Success response.</returns>
    [HttpPost("{id:guid}/send-to-machine/{machineId}")]
    public async Task<ActionResult> SendRecipeToMachine(Guid id, string machineId, [FromBody] string initiatedBy)
    {
        try
        {
            var recipe = await _dbContext.Recipes
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            if (!recipe.IsApproved)
            {
                return BadRequest("Recipe must be approved before sending to machine.");
            }

            var machine = await _dbContext.Machines
                .FirstOrDefaultAsync(m => m.SerialNumber == machineId);

            if (machine == null)
            {
                return NotFound($"Machine with ID {machineId} not found.");
            }

            // Create recipe command for the machine
            var recipeCommand = new
            {
                RecipeId = recipe.Id,
                RecipeCode = recipe.Code,
                RecipeName = recipe.Name,
                TankTemperature = recipe.TankTemperature,
                FountainTemperature = recipe.FountainTemperature,
                MixerSpeed = recipe.MixerSpeed,
                FountainEnabled = recipe.FountainEnabled,
                MoldHeaterTemperature = recipe.MoldHeaterTemperature,
                VibrationIntensity = recipe.VibrationIntensity,
                VibrationHeaterTemperature = recipe.VibrationHeaterTemperature,
                PedalEnabled = recipe.PedalEnabled,
                PedalOnTimerSeconds = recipe.PedalOnTimerSeconds,
                PedalPiggyRotation = recipe.PedalPiggyRotation,
                HeatingGoal = recipe.HeatingGoal,
                CoolingGoal = recipe.CoolingGoal,
                PouringGoal = recipe.PouringGoal,
                TemperatureTolerance = recipe.TemperatureTolerance,
                EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes
            };

            // Send command to machine via RabbitMQ
            await _messagingService.SendCommandAsync(
                machineId,
                "LOAD_RECIPE",
                new Dictionary<string, object> { { "recipe", recipeCommand } },
                initiatedBy);

            _logger.LogInformation("Sent recipe {RecipeId} - {RecipeName} to machine {MachineId} by {InitiatedBy}",
                recipe.Id, recipe.Name, machineId, initiatedBy);

            return Ok(new { Message = $"Recipe '{recipe.Name}' sent to machine '{machineId}' successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending recipe {RecipeId} to machine {MachineId}", id, machineId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while sending the recipe to the machine.");
        }
    }

    /// <summary>
    /// Clones an existing recipe.
    /// </summary>
    /// <param name="id">The recipe ID to clone.</param>
    /// <param name="newCode">The new recipe code.</param>
    /// <param name="newName">The new recipe name.</param>
    /// <returns>The cloned recipe.</returns>
    [HttpPost("{id:guid}/clone")]
    public async Task<ActionResult<ApiRecipeDto>> CloneRecipe(Guid id, [FromBody] CloneRecipeDto cloneDto)
    {
        try
        {
            var originalRecipe = await _dbContext.Recipes
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (originalRecipe == null)
            {
                return NotFound($"Recipe with ID {id} not found.");
            }

            // Check if new code already exists
            var existingRecipe = await _dbContext.Recipes
                .FirstOrDefaultAsync(r => r.Code == cloneDto.NewCode);

            if (existingRecipe != null)
            {
                return Conflict($"Recipe with code '{cloneDto.NewCode}' already exists.");
            }

            // Clone the recipe
            var clonedRecipe = originalRecipe.Clone(cloneDto.NewCode, cloneDto.NewName);

            _dbContext.Recipes.Add(clonedRecipe);
            await _dbContext.SaveChangesAsync();

            var recipeDto = MapToDto(clonedRecipe);

            _logger.LogInformation("Cloned recipe {OriginalRecipeId} to new recipe {ClonedRecipeId} - {ClonedRecipeName}",
                originalRecipe.Id, clonedRecipe.Id, clonedRecipe.Name);

            return CreatedAtAction(nameof(GetRecipe), new { id = clonedRecipe.Id }, recipeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cloning recipe {RecipeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while cloning the recipe.");
        }
    }

    private static ApiRecipeDto MapToDto(Recipe recipe)
    {
        return new ApiRecipeDto
        {
            Id = recipe.Id,
            Name = recipe.Name,
            Code = recipe.Code,
            Description = recipe.Description,
            TankTemperature = recipe.TankTemperature,
            FountainTemperature = recipe.FountainTemperature,
            HeatingTemperature = recipe.HeatingTemperature,
            CoolingTemperature = recipe.CoolingTemperature,
            PouringTemperature = recipe.PouringTemperature,
            TemperatureTolerance = recipe.TemperatureTolerance,
            MixerSpeed = recipe.MixerSpeed,
            FountainEnabled = recipe.FountainEnabled,
            MoldHeaterTemperature = recipe.MoldHeaterTemperature,
            VibrationIntensity = recipe.VibrationIntensity,
            VibrationHeaterTemperature = recipe.VibrationHeaterTemperature,
            PedalEnabled = recipe.PedalEnabled,
            PedalOnTimerSeconds = recipe.PedalOnTimerSeconds,
            PedalPiggyRotation = recipe.PedalPiggyRotation,
            HeatingGoal = recipe.HeatingGoal,
            CoolingGoal = recipe.CoolingGoal,
            PouringGoal = recipe.PouringGoal,
            EstimatedCycleTimeMinutes = recipe.EstimatedCycleTimeMinutes,
            Version = recipe.Version,
            IsActive = recipe.IsActive,
            IsApproved = recipe.IsApproved,
            CreatedAt = recipe.CreatedAt,
            LastModifiedAt = recipe.LastModifiedAt,
            ApprovedBy = recipe.ApprovedBy,
            ApprovedAt = recipe.ApprovedAt,
            Steps = recipe.Steps.Select(s => new RecipeStepDto
            {
                Id = s.Id,
                StepNumber = s.StepNumber,
                Description = s.Description,
                DurationMinutes = s.DurationMinutes,
                TargetTemperature = s.TargetTemperature
            }).OrderBy(s => s.StepNumber).ToList()
        };
    }
}

/// <summary>
/// Data transfer object for cloning a recipe.
/// </summary>
public class CloneRecipeDto
{
    /// <summary>
    /// Gets or sets the new recipe code.
    /// </summary>
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(50)]
    public string NewCode { get; set; } = default!;

    /// <summary>
    /// Gets or sets the new recipe name.
    /// </summary>
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string NewName { get; set; } = default!;
}
