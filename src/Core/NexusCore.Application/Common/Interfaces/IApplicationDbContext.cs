using Microsoft.EntityFrameworkCore;
using NexusCore.Core.Entities;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Users;
using NexusCore.Domain.Users.Entities;

namespace NexusCore.Application.Common.Interfaces;

/// <summary>
/// واجهة سياق قاعدة البيانات للتطبيق.
/// </summary>
public interface IApplicationDbContext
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

    // MTI Machines (للاتصال والتحكم)
    DbSet<MTIMachine> MTIMachines { get; }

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
    DbSet<User> Users { get; }
    DbSet<UserRoleAssignment> UserRoles { get; }
    DbSet<UserSession> UserSessions { get; }
    DbSet<UserAuditLog> UserAuditLogs { get; }

    /// <summary>
    /// حفظ التغييرات في قاعدة البيانات.
    /// </summary>
    /// <param name="cancellationToken">رمز الإلغاء.</param>
    /// <returns>عدد الصفوف المتأثرة.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
