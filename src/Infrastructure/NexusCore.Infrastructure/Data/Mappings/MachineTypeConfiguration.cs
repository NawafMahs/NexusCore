namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="MachineType"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class MachineTypeConfiguration : IEntityTypeConfiguration<MachineType>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="MachineType"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="MachineType"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<MachineType> builder)
    {
        // Map entity to "MachineTypes" table
        builder.ToTable("MachineTypes");

        // Configure TypeName property: required, max length 100
        builder.Property(mt => mt.TypeName)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Description property: required, max length 500
        builder.Property(mt => mt.Description)
               .IsRequired()
               .HasMaxLength(500);

        // Configure IsActive property: default value is true
        builder.Property(mt => mt.IsActive)
               .HasDefaultValue(true);

        // Configure CreatedAt property: required, default value is current UTC date/time
        builder.Property(mt => mt.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure MaxOperatingTemp property: optional, precision and scale
        builder.Property(mt => mt.MaxOperatingTemp)
               .HasPrecision(10, 2);

        // Configure MinOperatingTemp property: optional, precision and scale
        builder.Property(mt => mt.MinOperatingTemp)
               .HasPrecision(10, 2);

        // Configure MaintenanceIntervalHours property: required
        builder.Property(mt => mt.MaintenanceIntervalHours)
               .IsRequired()
               .HasDefaultValue(720); // 30 days default

        // Configure MaxPowerCapacity property: precision and scale
        builder.Property(mt => mt.MaxPowerCapacity)
               .HasPrecision(10, 2);

        // Configure Weight property: precision and scale
        builder.Property(mt => mt.Weight)
               .HasPrecision(10, 2);

        // Configure Manufacturer property: required, max length 200
        builder.Property(mt => mt.Manufacturer)
               .IsRequired()
               .HasMaxLength(200);

        // Configure ModelSeries property: required, max length 200
        builder.Property(mt => mt.ModelSeries)
               .IsRequired()
               .HasMaxLength(200);

        // Configure VoltageRange property: required, max length 100
        builder.Property(mt => mt.VoltageRange)
               .IsRequired()
               .HasMaxLength(100);

        // Configure FrequencyRange property: required, max length 100
        builder.Property(mt => mt.FrequencyRange)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Dimensions property: required, max length 200
        builder.Property(mt => mt.Dimensions)
               .IsRequired()
               .HasMaxLength(200);

        // Configure SafetyFeatures property: required, max length 500
        builder.Property(mt => mt.SafetyFeatures)
               .IsRequired()
               .HasMaxLength(500);

        // Configure MaintenanceRequirements property: required, max length 500
        builder.Property(mt => mt.MaintenanceRequirements)
               .IsRequired()
               .HasMaxLength(500);

        // Configure UpdatedAt property: optional
        builder.Property(mt => mt.UpdatedAt);
    }
}




