namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="Recipe"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="Recipe"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="Recipe"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        // Map entity to "Recipes" table
        builder.ToTable("Recipes");

        // Configure Name property: required, max length 100
        builder.Property(r => r.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Code property: required, max length 50
        builder.Property(r => r.Code)
               .IsRequired()
               .HasMaxLength(50);
               
        builder.HasIndex(r => r.Code)
               .IsUnique();

        // Configure Description property: optional, max length 500
        builder.Property(r => r.Description)
               .HasMaxLength(500);

        // Configure HeatingTemperature property: required, precision and scale
        builder.Property(r => r.HeatingTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        // Configure CoolingTemperature property: required, precision and scale
        builder.Property(r => r.CoolingTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        // Configure PouringTemperature property: required, precision and scale
        builder.Property(r => r.PouringTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        // Configure TemperatureTolerance property: required, precision and scale
        builder.Property(r => r.TemperatureTolerance)
               .HasPrecision(5, 2)
               .HasDefaultValue(2.0m);

        // Configure chocolate tempering specific properties
        builder.Property(r => r.TankTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.FountainTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.MixerSpeed)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.MoldHeaterTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.VibrationIntensity)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.VibrationHeaterTemperature)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.PedalPiggyRotation)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.HeatingGoal)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.CoolingGoal)
               .HasPrecision(10, 2)
               .IsRequired();

        builder.Property(r => r.PouringGoal)
               .HasPrecision(10, 2)
               .IsRequired();

        // Configure boolean properties
        builder.Property(r => r.FountainEnabled)
               .HasDefaultValue(true);

        builder.Property(r => r.PedalEnabled)
               .HasDefaultValue(true);

        // Configure EstimatedCycleTimeMinutes property: required
        builder.Property(r => r.EstimatedCycleTimeMinutes)
               .HasDefaultValue(30);

        // Configure Version property: required
        builder.Property(r => r.Version)
               .HasDefaultValue(1)
               .IsRequired();

        // Configure IsActive property: required, default value is true
        builder.Property(r => r.IsActive)
               .HasDefaultValue(true);

        // Configure IsApproved property: required, default value is false
        builder.Property(r => r.IsApproved)
               .HasDefaultValue(false);

        // Configure CreatedAt property: required, default value is current UTC date/time
        builder.Property(r => r.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure LastModifiedAt property: optional
        builder.Property(r => r.LastModifiedAt);

        // Configure ApprovedBy property: optional, max length 100
        builder.Property(r => r.ApprovedBy)
               .HasMaxLength(100);

        // Configure ApprovedAt property: optional
        builder.Property(r => r.ApprovedAt);

        // Configure MachineRef property: required
        builder.Property(r => r.MachineRef)
               .IsRequired();

        // Configure collection relationships
        builder.HasMany(r => r.Steps)
               .WithOne(rs => rs.Recipe)
               .HasForeignKey(rs => rs.RecipeRef)
               .OnDelete(DeleteBehavior.Cascade);
               
       //  builder.HasMany(r => r.OperationLogs)
       //         .WithOne()
       //         .HasForeignKey("RecipeRef")
       //         .OnDelete(DeleteBehavior.SetNull);
               
        // Configure the relationship with Machine using MachineRef
        builder.HasOne<NexusCore.Domain.Machines.Entities.Machine>()
               .WithMany(m => m.Recipes)
               .HasForeignKey(r => r.MachineRef)
               .OnDelete(DeleteBehavior.Restrict);
    }
}