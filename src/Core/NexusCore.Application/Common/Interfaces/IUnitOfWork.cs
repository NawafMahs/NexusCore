using NexusCore.Core.Repositories;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Users;
using NexusCore.Domain.Users.Entities;

namespace NexusCore.Application.Common.Interfaces;

/// <summary>
/// Unit of Work interface for managing transactions and repositories.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Gets the machine repository.
    /// </summary>
    IRepository<Machine> Machines { get; }

    /// <summary>
    /// Gets the machine type repository.
    /// </summary>
    IRepository<MachineType> MachineTypes { get; }

    /// <summary>
    /// Gets the machine configuration repository.
    /// </summary>
    IRepository<MachineConfiguration> MachineConfigurations { get; }

    /// <summary>
    /// Gets the machine settings repository.
    /// </summary>
    IRepository<MachineSettings> MachineSettings { get; }

    /// <summary>
    /// Gets the machine parameters repository.
    /// </summary>
    IRepository<MachineParameters> MachineParameters { get; }

    /// <summary>
    /// Gets the machine mapping repository.
    /// </summary>
    IRepository<MachineMapping> MachineMappings { get; }

    /// <summary>
    /// Gets the machine screen repository.
    /// </summary>
    IRepository<MachineScreen> MachineScreens { get; }

    /// <summary>
    /// Gets the machine operation log repository.
    /// </summary>
    IRepository<MachineOperationLog> MachineOperationLogs { get; }

    /// <summary>
    /// Gets the recipe repository.
    /// </summary>
    IRepository<Recipe> Recipes { get; }

    /// <summary>
    /// Gets the recipe step repository.
    /// </summary>
    IRepository<RecipeStep> RecipeSteps { get; }

    /// <summary>
    /// Gets the sensor repository.
    /// </summary>
    IRepository<Sensor> Sensors { get; }

    /// <summary>
    /// Gets the sensor type repository.
    /// </summary>
    IRepository<SensorType> SensorTypes { get; }

    /// <summary>
    /// Gets the sensor reading repository.
    /// </summary>
    IRepository<SensorReading> SensorReadings { get; }

    /// <summary>
    /// Gets the machine sensor repository.
    /// </summary>
    IRepository<MachineSensor> MachineSensors { get; }

    /// <summary>
    /// Gets the company repository.
    /// </summary>
    IRepository<Company> Companies { get; }

    /// <summary>
    /// Gets the branch repository.
    /// </summary>
    IRepository<Branch> Branches { get; }

    /// <summary>
    /// Gets the user repository.
    /// </summary>
    IRepository<User> Users { get; }

    /// <summary>
    /// Gets the user role assignment repository.
    /// </summary>
    IRepository<UserRoleAssignment> UserRoles { get; }

    /// <summary>
    /// Gets the user session repository.
    /// </summary>
    IRepository<UserSession> UserSessions { get; }

    /// <summary>
    /// Gets the user audit log repository.
    /// </summary>
    IRepository<UserAuditLog> UserAuditLogs { get; }

    /// <summary>
    /// Saves all changes made in this unit of work.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new transaction.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction.</returns>
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents a database transaction.
/// </summary>
public interface ITransaction : IDisposable
{
    /// <summary>
    /// Commits the transaction.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the transaction.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
