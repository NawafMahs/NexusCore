using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Users.Entities;

namespace NexusCore.Query.Abstractions;

/// <summary>
/// Interface for the query database context.
/// This provides read-only access to entities for query operations.
/// </summary>
public interface IQueryDbContext
{
    // Companies
    DbSet<Company> Companies { get; }
    DbSet<Branch> Branches { get; }

    // Machines
    DbSet<Machine> Machines { get; }
    DbSet<MachineType> MachineTypes { get; }
    DbSet<MachineOperationLog> MachineOperationLogs { get; }
    DbSet<MachineOutput> MachineOutputs { get; }
    DbSet<OutputType> OutputTypes { get; }

    // Sensors
    DbSet<Sensor> Sensors { get; }
    DbSet<SensorType> SensorTypes { get; }
    DbSet<SensorReading> SensorReadings { get; }
    DbSet<MachineSensor> MachineSensors { get; }

    // Recipes
    DbSet<Recipe> Recipes { get; }
    DbSet<RecipeStep> RecipeSteps { get; }
    DbSet<RecipeExecution> RecipeExecutions { get; }

    // Users
    // DbSet<User> Users { get; }

    // MTI Machines
    // DbSet<MTIMachine> MTIMachines { get; }

    // User Management
    // DbSet<UserRoleAssignment> UserRoles { get; }
    // DbSet<UserSession> UserSessions { get; }
    // DbSet<UserAuditLog> UserAuditLogs { get; }
}
