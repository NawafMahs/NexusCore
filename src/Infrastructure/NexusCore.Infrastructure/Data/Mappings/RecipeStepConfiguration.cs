namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="RecipeStep"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class RecipeStepConfiguration : IEntityTypeConfiguration<RecipeStep>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="RecipeStep"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="RecipeStep"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<RecipeStep> builder)
    {
        // Map entity to "RecipeSteps" table
        builder.ToTable("RecipeSteps");

        // Configure primary key
        builder.HasKey(rs => rs.Id);

        // Configure RecipeRef property: required
        builder.Property(rs => rs.RecipeRef)
               .IsRequired();

        // Configure StepNumber property: required
        builder.Property(rs => rs.StepNumber)
               .IsRequired();

        // Configure Description property: required, max length 500
        builder.Property(rs => rs.Description)
               .IsRequired()
               .HasMaxLength(500);

        // Configure DurationMinutes property: required
        builder.Property(rs => rs.DurationMinutes)
               .IsRequired();

        // Configure TargetTemperature property: optional, precision and scale
        builder.Property(rs => rs.TargetTemperature)
               .HasPrecision(10, 2);

        // Configure relationships
        builder.HasOne(rs => rs.Recipe)
               .WithMany(r => r.Steps)
               .HasForeignKey(rs => rs.RecipeRef)
               .OnDelete(DeleteBehavior.Cascade);
               
        // Create a unique constraint for step number within a recipe
        builder.HasIndex(rs => new { rs.RecipeRef, rs.StepNumber })
               .IsUnique();
    }
}

