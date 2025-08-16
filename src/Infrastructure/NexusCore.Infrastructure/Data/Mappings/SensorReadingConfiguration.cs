namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="SensorReading"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class SensorReadingConfiguration : IEntityTypeConfiguration<SensorReading>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="SensorReading"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="SensorReading"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<SensorReading> builder)
    {
        // Map entity to "SensorReadings" table
        builder.ToTable("SensorReadings");

        // Configure primary key
        builder.HasKey(sr => sr.Id);

        // Configure SensorRef property: required
        builder.Property(sr => sr.SensorRef)
               .IsRequired();

        // Configure Timestamp property: required
        builder.Property(sr => sr.Timestamp)
               .IsRequired();
               
        // Add an index on the timestamp column for faster querying of time-series data
        builder.HasIndex(sr => sr.Timestamp);

        // Configure Value property: required, precision and scale
        builder.Property(sr => sr.Value)
               .HasPrecision(18, 6)
               .IsRequired();

        // Configure Quality property: enum as string
        builder.Property(sr => sr.Quality)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        // Configure IsProcessed property: default value is false
        builder.Property(sr => sr.IsProcessed)
               .HasDefaultValue(false);

        // Configure ProcessedAt property: optional
        builder.Property(sr => sr.ProcessedAt);

        // Configure Notes property: optional, max length 500
        builder.Property(sr => sr.Notes)
               .HasMaxLength(500);

        // Configure relationships
        builder.HasOne(sr => sr.Sensor)
               .WithMany(s => s.Readings)
               .HasForeignKey(sr => sr.SensorRef)
               .OnDelete(DeleteBehavior.Restrict);
               
        // Create a composite index for faster querying by sensor and timestamp
        builder.HasIndex(sr => new { sr.SensorRef, sr.Timestamp });
    }
}

