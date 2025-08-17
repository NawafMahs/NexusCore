namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Sensors.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="SensorType"/> entity.
/// </summary>
public class SensorTypeConfiguration : IEntityTypeConfiguration<SensorType>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="SensorType"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="SensorType"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<SensorType> builder)
    {
        // Map entity to "SensorTypes" table
        builder.ToTable("SensorTypes");

        // Configure Name property: required, max length 100
        builder.Property(st => st.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Description property: required, max length 500
        builder.Property(st => st.Description)
               .IsRequired()
               .HasMaxLength(500);

        // Configure DefaultMinValue property: optional, precision and scale
        builder.Property(st => st.DefaultMinValue)
               .HasPrecision(18, 6);

        // Configure DefaultMaxValue property: optional, precision and scale
        builder.Property(st => st.DefaultMaxValue)
               .HasPrecision(18, 6);

        // Configure MeasurementUnit property
        builder.Property(st => st.MeasurementUnit)
               .IsRequired()
               .HasMaxLength(50);

        // Configure IsActive property: default value is true
        builder.Property(st => st.IsActive)
               .HasDefaultValue(true);
    }
}