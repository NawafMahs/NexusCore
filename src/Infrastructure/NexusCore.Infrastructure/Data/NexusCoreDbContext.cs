using Microsoft.EntityFrameworkCore;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Entities;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Domain.Users;
using NexusCore.Domain.Users.Entities;
using System.Reflection;

namespace NexusCore.Infrastructure.Data
{
    public class NexusCoreDbContext : DbContext, IApplicationDbContext
    {
        public NexusCoreDbContext(DbContextOptions<NexusCoreDbContext> options)
            : base(options)
        {
        }

        // Companies
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Branch> Branches { get; set; } = null!;

        // Machines
        public DbSet<NexusCore.Domain.Machines.Entities.Machine> Machines { get; set; } = null!;
        public DbSet<MachineType> MachineTypes { get; set; } = null!;
        public DbSet<MachineOperationLog> MachineOperationLogs { get; set; } = null!;
        public DbSet<MachineOutput> MachineOutputs { get; set; } = null!;
        public DbSet<OutputType> OutputTypes { get; set; } = null!;

        // Sensors
        public DbSet<Sensor> Sensors { get; set; } = null!;
        public DbSet<SensorType> SensorTypes { get; set; } = null!;
        public DbSet<SensorReading> SensorReadings { get; set; } = null!;
        public DbSet<MachineSensor> MachineSensors { get; set; } = null!;

        // Recipes
        public DbSet<Recipe> Recipes { get; set; } = null!;
        public DbSet<RecipeStep> RecipeSteps { get; set; } = null!;
        public DbSet<RecipeExecution> RecipeExecutions { get; set; } = null!;

        // Users
        public DbSet<User> Users { get; set; } = null!;

        // MTI Machines (للاتصال والتحكم)
        public DbSet<MTIMachine> MTIMachines { get; set; } = null!;

        // User Management
        public DbSet<UserRoleAssignment> UserRoles { get; set; } = null!;
        public DbSet<UserSession> UserSessions { get; set; } = null!;
        public DbSet<UserAuditLog> UserAuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure base entity types
            modelBuilder.Entity<BaseEntity>()
                .UseTptMappingStrategy();
                
            // Ignore abstract DomainEvent type entirely
            modelBuilder.Ignore<DomainEvent>();
            
            // Ignore DomainEvents collection on AggregateRoot
            modelBuilder.Entity<AggregateRoot>()
                .Ignore(e => e.DomainEvents);
            
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                
                // Ignore navigation collections to simplify the model
                entity.Ignore(u => u.AuditLogs);
                entity.Ignore(u => u.Sessions);
                entity.Ignore(u => u.Roles);
            });
            
            // Configure UserAuditLog entity
            modelBuilder.Entity<UserAuditLog>(entity =>
            {
                entity.ToTable("UserAuditLogs");
                entity.Ignore(a => a.Metadata);
                entity.Ignore(a => a.User);
            });
            
            // Configure UserSession entity
            modelBuilder.Entity<UserSession>(entity =>
            {
                entity.ToTable("UserSessions");
                entity.Ignore(s => s.Metadata);
                entity.Ignore(s => s.User);
            });
            
            // Configure UserRoleAssignment entity
            modelBuilder.Entity<UserRoleAssignment>(entity =>
            {
                entity.ToTable("UserRoles");
                entity.Ignore(r => r.Metadata);
                entity.Ignore(r => r.User);
            });

            
          
            // Apply all configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}