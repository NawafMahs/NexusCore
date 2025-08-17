namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="MachineSensor"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class MachineSensorConfiguration : IEntityTypeConfiguration<MachineSensor>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="MachineSensor"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="MachineSensor"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<MachineSensor> builder)
    {
        // Map entity to "MachineSensors" table
        builder.ToTable("MachineSensors");

        // Configure Name property: required, max length 100
        builder.Property(ms => ms.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Configure MinValue property: required, precision and scale
        builder.Property(ms => ms.MinValue)
               .HasPrecision(18, 6);

        // Configure MaxValue property: required, precision and scale
        builder.Property(ms => ms.MaxValue)
               .HasPrecision(18, 6);

        // Configure WarningLowThreshold property: required, precision and scale
        builder.Property(ms => ms.WarningLowThreshold)
               .HasPrecision(18, 6);

        // Configure WarningHighThreshold property: required, precision and scale
        builder.Property(ms => ms.WarningHighThreshold)
               .HasPrecision(18, 6);

        // Configure CriticalLowThreshold property: optional, precision and scale
        builder.Property(ms => ms.CriticalLowThreshold)
               .HasPrecision(18, 6);

        // Configure CriticalHighThreshold property: optional, precision and scale
        builder.Property(ms => ms.CriticalHighThreshold)
               .HasPrecision(18, 6);

        // Configure IsActive property: default value is true
        builder.Property(ms => ms.IsActive)
               .HasDefaultValue(true);

        // Configure ConfiguredAt property: required, default value is current UTC date/time
        builder.Property(ms => ms.ConfiguredAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure LastCalibrationDate property: optional
        builder.Property(ms => ms.LastCalibrationDate);

        // Configure CalibrationIntervalDays property: required
        builder.Property(ms => ms.CalibrationIntervalDays)
               .HasDefaultValue(90);

        // Configure foreign keys and relationships
        builder.Property(ms => ms.MachineRef)
               .IsRequired();
               
        builder.Property(ms => ms.SensorRef)
               .IsRequired();
               
        // Configure relationships with NO ACTION to avoid cascade delete cycles
        builder.HasOne(ms => ms.Machine)
               .WithMany(m => m.Sensors)
               .HasForeignKey(ms => ms.MachineRef)
               .OnDelete(DeleteBehavior.Cascade); // Using Cascade on one side only
               
        builder.HasOne(ms => ms.Sensor)
               .WithMany()
               .HasForeignKey(ms => ms.SensorRef)
               .OnDelete(DeleteBehavior.NoAction); // Using NoAction to prevent multiple cascade paths
               
        // Configure collection relationships
        builder.HasMany(ms => ms.Readings)
               .WithOne()
               .HasForeignKey("MachineSensorRef")
               .OnDelete(DeleteBehavior.Cascade);
    }
}