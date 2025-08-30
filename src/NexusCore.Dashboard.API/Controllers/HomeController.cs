using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using NexusCore.Dashboard.API.Models;
using NexusCore.Infrastructure.Data;

namespace NexusCore.Dashboard.API.Controllers;

[ApiVersion("1.0")]
[Route("api/[controller]")]
[ApiController]
public class HomeController : ControllerBase
{
    private readonly ILogger<HomeController> _logger;
    private readonly DataSeeder _dataSeeder;

    public HomeController(ILogger<HomeController> logger, DataSeeder dataSeeder)
    {
        _logger = logger;
        _dataSeeder = dataSeeder;
    }

    [HttpGet]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public IActionResult Get() =>
        Ok(ApiResponse<string>.Ok("API is running successfully", "Welcome to NexusCore Dashboard API"));

    [HttpGet("status")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public IActionResult GetStatus() =>
        Ok(ApiResponse<string>.Ok("Healthy", "API Status"));

    [HttpPost("test-seeding")]
    public async Task<IActionResult> TestSeeding()
    {
        try
        {
            _logger.LogInformation("🧪 Manual seeding test triggered");
            await _dataSeeder.SeedAsync();
            return Ok("Seeding completed successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Manual seeding test failed: {Message}", ex.Message);
            return BadRequest($"Seeding failed: {ex.Message}");
        }
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}





