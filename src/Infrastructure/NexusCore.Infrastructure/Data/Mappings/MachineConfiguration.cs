namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Infrastructure.Data.ValueConverters;

/// <summary>
/// Entity Framework Core configuration for the <see cref="Machine"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class MachineConfiguration : IEntityTypeConfiguration<Machine>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="Machine"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="Machine"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<Machine> builder)
    {
        // Map entity to "Machines" table
        builder.ToTable("Machines");

        // Configure SerialNumber property: required, max length 100
        builder.Property(m => m.SerialNumber)
               .IsRequired()
               .HasMaxLength(100);

        // Configure ModelNumber property: required, max length 100
        builder.Property(m => m.ModelNumber)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Status using a value converter
        builder.Property(m => m.Status)
               .HasConversion(new MachineStatusConverter())
               .HasColumnName("Status")
               .HasMaxLength(50)
               .IsRequired();

        // Configure IsActive property: default value is true
        builder.Property(m => m.IsActive)
               .HasDefaultValue(true);

        // Configure CreatedDate property: required, default value is current UTC date/time
        builder.Property(m => m.CreatedDate)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure InstallationDate property: optional
        builder.Property(m => m.InstallationDate);

        // Configure LastMaintenanceDate property: optional
        builder.Property(m => m.LastMaintenanceDate);

        // Configure NextMaintenanceDate property: optional
        builder.Property(m => m.NextMaintenanceDate);

        // Configure CurrentBatchNumber property: optional, max length 100
        builder.Property(m => m.CurrentBatchNumber)
               .HasMaxLength(100);

        // Configure ProductionStartedAt property: optional
        builder.Property(m => m.ProductionStartedAt);

        // Configure TotalOperatingHours property: required, precision and scale
        builder.Property(m => m.TotalOperatingHours)
               .HasPrecision(10, 2)
               .HasDefaultValue(0);

        // Configure TotalBatchesProduced property: required
        builder.Property(m => m.TotalBatchesProduced)
               .HasDefaultValue(0);

        // Configure foreign keys and relationships
        builder.Property(m => m.BranchRef)
               .IsRequired();

        builder.Property(m => m.MachineTypeRef)
               .IsRequired();

        // Configure relationships
        builder.HasOne(m => m.Branch)
               .WithMany()
               .HasForeignKey(m => m.BranchRef)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Type)
               .WithMany()
               .HasForeignKey(m => m.MachineTypeRef)
               .OnDelete(DeleteBehavior.Restrict);

        // Optional relationship with current recipe
        builder.Property(m => m.RecipeRef)
               .IsRequired(false);  // Make the foreign key column nullable
               
        builder.HasOne(m => m.CurrentRecipe)
               .WithMany(r=>r.Machines)  // Changed from r => r.Machines to avoid circular reference
               .HasForeignKey(m => m.RecipeRef)
               .IsRequired(true)
               .OnDelete(DeleteBehavior.Restrict);  // Changed from Restrict to SetNull

        // Configure collection relationships
        builder.HasMany(m => m.Sensors)
               .WithOne(s => s.Machine)
               .HasForeignKey(s => s.MachineRef);  // Fixed property name from SensorRef to MachineRef
               // Not setting OnDelete here - let the other side control it

        builder.HasMany(m => m.OperationLogs)
               .WithOne(ol => ol.Machine)
               .HasForeignKey(ol => ol.MachineRef)
               .OnDelete(DeleteBehavior.NoAction);  // Changed from Cascade to NoAction
    }
}