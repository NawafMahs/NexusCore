namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="MachineOutput"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class MachineOutputConfiguration : IEntityTypeConfiguration<MachineOutput>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="MachineOutput"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="MachineOutput"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<MachineOutput> builder)
    {
        // Map entity to "MachineOutputs" table
        builder.ToTable("MachineOutputs");

        // Configure primary key
        builder.HasKey(mo => mo.Id);

        // Configure MachineRef property: required
        builder.Property(mo => mo.MachineRef)
               .IsRequired();

        // Configure OutputTypeRef property: required
        builder.Property(mo => mo.OutputTypeRef)
               .IsRequired();

        // Configure OutputName property: required, max length 100
        builder.Property(mo => mo.OutputName)
               .IsRequired()
               .HasMaxLength(100);

        // Configure CurrentStatus property: required, default false
        builder.Property(mo => mo.CurrentStatus)
               .IsRequired()
               .HasDefaultValue(false);

        // Configure IsActive property: required, default true
        builder.Property(mo => mo.IsActive)
               .IsRequired()
               .HasDefaultValue(true);

        // Configure relationships
        builder.HasOne(mo => mo.Machine)
               .WithMany()
               .HasForeignKey(mo => mo.MachineRef)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mo => mo.OutputType)
               .WithMany(ot => ot.Outputs)
               .HasForeignKey(mo => mo.OutputTypeRef)
               .OnDelete(DeleteBehavior.Restrict);
    }
}