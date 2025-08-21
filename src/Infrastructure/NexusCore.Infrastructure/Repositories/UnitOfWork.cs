using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Repositories;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Users;
using NexusCore.Domain.Users.Entities;
using NexusCore.Infrastructure.Data;

namespace NexusCore.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementation using Entity Framework Core.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    // Lazy-loaded repositories
    private IRepository<Machine>? _machines;
    private IRepository<MachineType>? _machineTypes;
    private IRepository<MachineConfiguration>? _machineConfigurations;
    private IRepository<MachineSettings>? _machineSettings;
    private IRepository<MachineParameters>? _machineParameters;
    private IRepository<MachineMapping>? _machineMappings;
    private IRepository<MachineScreen>? _machineScreens;
    private IRepository<MachineOperationLog>? _machineOperationLogs;
    private IRepository<Recipe>? _recipes;
    private IRepository<RecipeStep>? _recipeSteps;
    private IRepository<Sensor>? _sensors;
    private IRepository<SensorType>? _sensorTypes;
    private IRepository<SensorReading>? _sensorReadings;
    private IRepository<MachineSensor>? _machineSensors;
    private IRepository<Company>? _companies;
    private IRepository<Branch>? _branches;
    private IRepository<User>? _users;
    private IRepository<UserRoleAssignment>? _userRoles;
    private IRepository<UserSession>? _userSessions;
    private IRepository<UserAuditLog>? _userAuditLogs;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public IRepository<Machine> Machines =>
        _machines ??= new Repository<Machine>(_context);

    /// <inheritdoc />
    public IRepository<MachineType> MachineTypes =>
        _machineTypes ??= new Repository<MachineType>(_context);

    /// <inheritdoc />
    public IRepository<MachineConfiguration> MachineConfigurations =>
        _machineConfigurations ??= new Repository<MachineConfiguration>(_context);

    /// <inheritdoc />
    public IRepository<MachineSettings> MachineSettings =>
        _machineSettings ??= new Repository<MachineSettings>(_context);

    /// <inheritdoc />
    public IRepository<MachineParameters> MachineParameters =>
        _machineParameters ??= new Repository<MachineParameters>(_context);

    /// <inheritdoc />
    public IRepository<MachineMapping> MachineMappings =>
        _machineMappings ??= new Repository<MachineMapping>(_context);

    /// <inheritdoc />
    public IRepository<MachineScreen> MachineScreens =>
        _machineScreens ??= new Repository<MachineScreen>(_context);

    /// <inheritdoc />
    public IRepository<MachineOperationLog> MachineOperationLogs =>
        _machineOperationLogs ??= new Repository<MachineOperationLog>(_context);

    /// <inheritdoc />
    public IRepository<Recipe> Recipes =>
        _recipes ??= new Repository<Recipe>(_context);

    /// <inheritdoc />
    public IRepository<RecipeStep> RecipeSteps =>
        _recipeSteps ??= new Repository<RecipeStep>(_context);

    /// <inheritdoc />
    public IRepository<Sensor> Sensors =>
        _sensors ??= new Repository<Sensor>(_context);

    /// <inheritdoc />
    public IRepository<SensorType> SensorTypes =>
        _sensorTypes ??= new Repository<SensorType>(_context);

    /// <inheritdoc />
    public IRepository<SensorReading> SensorReadings =>
        _sensorReadings ??= new Repository<SensorReading>(_context);

    /// <inheritdoc />
    public IRepository<MachineSensor> MachineSensors =>
        _machineSensors ??= new Repository<MachineSensor>(_context);

    /// <inheritdoc />
    public IRepository<Company> Companies =>
        _companies ??= new Repository<Company>(_context);

    /// <inheritdoc />
    public IRepository<Branch> Branches =>
        _branches ??= new Repository<Branch>(_context);

    /// <inheritdoc />
    public IRepository<User> Users =>
        _users ??= new Repository<User>(_context);

    /// <inheritdoc />
    public IRepository<UserRoleAssignment> UserRoles =>
        _userRoles ??= new Repository<UserRoleAssignment>(_context);

    /// <inheritdoc />
    public IRepository<UserSession> UserSessions =>
        _userSessions ??= new Repository<UserSession>(_context);

    /// <inheritdoc />
    public IRepository<UserAuditLog> UserAuditLogs =>
        _userAuditLogs ??= new Repository<UserAuditLog>(_context);

    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new EfTransaction(transaction);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the unit of work.
    /// </summary>
    /// <param name="disposing">Whether the method was called from Dispose().</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }

        _disposed = true;
    }
}
