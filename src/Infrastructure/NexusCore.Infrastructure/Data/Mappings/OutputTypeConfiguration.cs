namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="OutputType"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class OutputTypeConfiguration : IEntityTypeConfiguration<OutputType>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="OutputType"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="OutputType"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<OutputType> builder)
    {
        // Map entity to "OutputTypes" table
        builder.ToTable("OutputTypes");

        // Configure primary key
        builder.HasKey(ot => ot.Id);

        // Configure Name property: required, max length 100
        builder.Property(ot => ot.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Description property: required, max length 500
        builder.Property(ot => ot.Description)
               .IsRequired()
               .HasMaxLength(500);

        // Configure Category property: required, max length 100
        builder.Property(ot => ot.Category)
               .IsRequired()
               .HasMaxLength(100);

        // Configure collection relationships
        builder.HasMany(ot => ot.Outputs)
               .WithOne(mo => mo.OutputType)
               .HasForeignKey(mo => mo.OutputTypeRef)
               .OnDelete(DeleteBehavior.Restrict);
    }
}