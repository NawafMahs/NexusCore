namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="Sensor"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class SensorConfiguration : IEntityTypeConfiguration<Sensor>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="Sensor"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="Sensor"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<Sensor> builder)
    {
        // Map entity to "Sensors" table
        builder.ToTable("Sensors");

        // Configure primary key
        builder.HasKey(s => s.Id);

        // Configure SensorType enum property as string
        builder.Property(s => s.SensorType)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

        // Configure Name property: required, max length 100
        builder.Property(s => s.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Description property: optional, max length 500
        builder.Property(s => s.Description)
               .HasMaxLength(500);

        // Configure ModBusAddress property: required
        builder.Property(s => s.ModBusAddress)
               .IsRequired();

        // Configure UnitType property as string
        builder.Property(s => s.UnitType)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

        // Configure Manufacturer property: optional, max length 100
        builder.Property(s => s.Manufacturer)
               .HasMaxLength(100);

        // Configure ModelNumber property: optional, max length 100
        builder.Property(s => s.ModelNumber)
               .HasMaxLength(100);

        // Configure SerialNumber property: optional, max length 100
        builder.Property(s => s.SerialNumber)
               .HasMaxLength(100);

        // Configure IsActive property: default value is true
        builder.Property(s => s.IsActive)
               .HasDefaultValue(true);

        // Configure CreatedAt property: required, default value is current UTC date/time
        builder.Property(s => s.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure LastCalibratedAt property: optional
        builder.Property(s => s.LastCalibratedAt);

        // Configure LastCalibratedBy property: optional, max length 100
        builder.Property(s => s.LastCalibratedBy)
               .HasMaxLength(100);

        // Configure CalibrationIntervalDays property: required
        builder.Property(s => s.CalibrationIntervalDays)
               .HasDefaultValue(90);

        // Configure collection relationships
        builder.HasMany(s => s.Readings)
               .WithOne()
               .HasForeignKey("SensorId")
               .OnDelete(DeleteBehavior.Cascade);
    }
}

