namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Recipes.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="RecipeExecution"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class RecipeExecutionConfiguration : IEntityTypeConfiguration<RecipeExecution>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="RecipeExecution"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="RecipeExecution"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<RecipeExecution> builder)
    {
        // Map entity to "RecipeExecutions" table
        builder.ToTable("RecipeExecutions");

        // Configure primary key
        builder.HasKey(re => re.Id);

        // Configure MachineRef property: required
        builder.Property(re => re.MachineRef)
               .IsRequired();

        // Configure RecipeRef property: required
        builder.Property(re => re.RecipeRef)
               .IsRequired();

        // Configure StartTime property: required
        builder.Property(re => re.StartTime)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure EndTime property: required
        builder.Property(re => re.EndTime)
               .IsRequired();
               
        // Create an index on start time for efficient querying
        builder.HasIndex(re => re.StartTime);

        // Configure relationships
        builder.HasOne(re => re.Machine)
               .WithMany()
               .HasForeignKey(re => re.MachineRef)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(re => re.Recipe)
               .WithMany()
               .HasForeignKey(re => re.RecipeRef)
               .OnDelete(DeleteBehavior.Restrict);
    }
}