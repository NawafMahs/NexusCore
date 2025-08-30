using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Core;

namespace NexusCore.Infrastructure.Data;

/// <summary>
/// Responsible for seeding the database with initial data.
/// </summary>
public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(ApplicationDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Seeds the database with initial data.
    /// </summary>
    public async Task SeedAsync()
    {
        try
        {
            _logger.LogInformation("🚀 Starting database seeding process...");

            // Check if data already exists
            _logger.LogInformation("🔍 Checking if data already exists...");
            var existingCompanies = await _context.Companies.CountAsync();
            _logger.LogInformation("Found {Count} existing companies", existingCompanies);
            
            if (existingCompanies > 0)
            {
                _logger.LogInformation("⚠️ Database already contains data. Skipping seeding.");
                return;
            }

            _logger.LogInformation("✅ Database is empty, proceeding with seeding...");

            // Seed Companies
            _logger.LogInformation("🏢 Seeding Companies...");
            await SeedCompaniesAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Companies seeded successfully.");

            // Seed Branches
            _logger.LogInformation("🏭 Seeding Branches...");
            await SeedBranchesAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Branches seeded successfully.");

            // Seed Machine Types
            _logger.LogInformation("⚙️ Seeding Machine Types...");
            await SeedMachineTypesAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Machine Types seeded successfully.");

            // Seed Machines
            _logger.LogInformation("🤖 Seeding Machines...");
            await SeedMachinesAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Machines seeded successfully.");

            // Seed Sensors
            _logger.LogInformation("📡 Seeding Sensors...");
            await SeedSensorsAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Sensors seeded successfully.");

            // Seed Recipes
            _logger.LogInformation("📋 Seeding Recipes...");
            await SeedRecipesAsync();
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Recipes seeded successfully.");

            _logger.LogInformation("🎉 Database seeding completed successfully!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error occurred during database seeding. Details: {Message}", ex.Message);
            
            // Log inner exception details if available
            if (ex.InnerException != null)
            {
                _logger.LogError(ex.InnerException, "🔍 Inner exception details: {Message}", ex.InnerException.Message);
            }
            
            throw;
        }
    }

    private async Task SeedCompaniesAsync()
    {
        var company = Company.Create(
            name: "NexusCore Industries",
            address: "123 Industrial Park, Tech City, TC 12345",
            phoneNumber: "15550123",
            email: "info@nexuscore.com"
        );

        _context.Companies.Add(company);
        _logger.LogInformation("Added company: {CompanyName}", company.Name);
    }

    private async Task SeedBranchesAsync()
    {
        var company = await _context.Companies.FirstAsync();
        
        var branch = Branch.Create(
            name: "Main Production Facility",
            address: "456 Factory Street, Production City, PC 67890",
            phoneNumber: "15550456",
            email: "production@nexuscore.com",
            company: company
        );

        _context.Branches.Add(branch);
        _logger.LogInformation("Added branch: {BranchName}", branch.Name);
    }

    private async Task SeedMachineTypesAsync()
    {
        var machineTypes = new[]
        {
            new MachineType(
                "Ice Cream Machine", 
                "Industrial ice cream production machine",
                "NexusCore",
                "ICM-2000-Pro",
                5000.00m,
                "220-240V",
                "50-60Hz",
                2500.00m,
                "200x150x180cm",
                "Emergency stop, Safety covers, Temperature sensors",
                "Daily cleaning, Weekly maintenance check"
            ),
            new MachineType(
                "Frozen Yogurt Machine", 
                "Frozen yogurt production machine",
                "NexusCore",
                "FYM-1800-Pro",
                4500.00m,
                "220-240V",
                "50-60Hz",
                2200.00m,
                "180x140x170cm",
                "Emergency stop, Safety covers, Temperature sensors",
                "Daily cleaning, Weekly maintenance check"
            ),
            new MachineType(
                "Sorbet Machine", 
                "Sorbet production machine",
                "NexusCore",
                "SM-1600-Pro",
                4000.00m,
                "220-240V",
                "50-60Hz",
                2000.00m,
                "160x130x160cm",
                "Emergency stop, Safety covers, Temperature sensors",
                "Daily cleaning, Weekly maintenance check"
            )
        };

        _context.MachineTypes.AddRange(machineTypes);
        _logger.LogInformation("Added {Count} machine types", machineTypes.Length);
    }

    private async Task SeedMachinesAsync()
    {
        var company = await _context.Companies.FirstAsync();
        var branch = await _context.Branches.FirstAsync();
        var machineType = await _context.MachineTypes.FirstAsync();

        var machine = new Machine(
            name: "ICM-001",
            serialNumber: "SN-ICM-001-2024",
            modelNumber: "ICM-2000-Pro",
            branch: branch,
            machineType: machineType
        );

        _context.Machines.Add(machine);
        _logger.LogInformation("Added machine: {MachineName}", machine.Name);
    }

    private async Task SeedSensorsAsync()
    {
        var machine = await _context.Machines.FirstAsync();

        var sensors = new[]
        {
            new Sensor(SensorTypeEnum.TankBottomTemp, "Tank Bottom Temperature", 8, MeasurementUnitType.Temperature),
            new Sensor(SensorTypeEnum.TankWallTemp, "Tank Wall Temperature", 9, MeasurementUnitType.Temperature),
            new Sensor(SensorTypeEnum.PumpTemp, "Pump Temperature", 10, MeasurementUnitType.Temperature),
            new Sensor(SensorTypeEnum.FountainTemp, "Fountain Temperature", 11, MeasurementUnitType.Temperature),
            new Sensor(SensorTypeEnum.Pedal, "Pedal Sensor", 1, MeasurementUnitType.Boolean),
            new Sensor(SensorTypeEnum.CoverSensor, "Cover Sensor", 1, MeasurementUnitType.Boolean),
            new Sensor(SensorTypeEnum.EmergencyStop, "Emergency Stop", 1, MeasurementUnitType.Boolean)
        };

        _context.Sensors.AddRange(sensors);
        _logger.LogInformation("Added {Count} sensors", sensors.Length);
    }

    private async Task SeedRecipesAsync()
    {
        var machine = await _context.Machines.FirstAsync();

        var recipes = new[]
        {
            Recipe.Create(
                name: "Classic Vanilla Ice Cream",
                code: "VAN-001",
                heatingTemp: 85.0m,
                coolingTemp: -5.0m,
                pouringTemp: 2.0m,
                machineRef: machine.Id,
                description: "Traditional vanilla ice cream recipe with smooth texture"
            ),
            Recipe.Create(
                name: "Rich Chocolate Ice Cream",
                code: "CHOC-001",
                heatingTemp: 87.0m,
                coolingTemp: -4.0m,
                pouringTemp: 3.0m,
                machineRef: machine.Id,
                description: "Decadent chocolate ice cream with cocoa infusion"
            ),
            Recipe.Create(
                name: "Strawberry Sorbet",
                code: "STRAW-001",
                heatingTemp: 75.0m,
                coolingTemp: -8.0m,
                pouringTemp: 1.0m,
                machineRef: machine.Id,
                description: "Refreshing strawberry sorbet with natural fruit flavors"
            ),
            Recipe.Create(
                name: "Frozen Yogurt Base",
                code: "FROYO-001",
                heatingTemp: 80.0m,
                coolingTemp: -3.0m,
                pouringTemp: 4.0m,
                machineRef: machine.Id,
                description: "Healthy frozen yogurt base with probiotics"
            )
        };

        _context.Recipes.AddRange(recipes);
        _logger.LogInformation("Added {Count} recipes automatically assigned to machine {MachineId}", 
            recipes.Length, machine.Id);
    }
}
