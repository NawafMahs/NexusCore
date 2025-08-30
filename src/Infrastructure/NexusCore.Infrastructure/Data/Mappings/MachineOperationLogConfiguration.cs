namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.ValuesObject;

/// <summary>
/// Entity Framework Core configuration for the <see cref="MachineOperationLog"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class MachineOperationLogConfiguration : IEntityTypeConfiguration<MachineOperationLog>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="MachineOperationLog"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="MachineOperationLog"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<MachineOperationLog> builder)
    {
        // Map entity to "MachineOperationLogs" table
        builder.ToTable("MachineOperationLogs");

        // Configure MachineRef property: required
        builder.Property(mol => mol.MachineRef)
               .IsRequired();

        // Configure EventType property as string
        builder.Property(mol => mol.EventType)
               .HasConversion<string>()
               .HasMaxLength(50)
               .IsRequired();

        // Configure Description property: required, max length 500
        builder.Property(mol => mol.Description)
               .IsRequired()
               .HasMaxLength(500);

        // Configure LogTime property: required, default value is current UTC date/time
        builder.Property(mol => mol.LogTime)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure Severity property as string
        builder.Property(mol => mol.Severity)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        // Configure TriggeredBy property: required, max length 100
        builder.Property(mol => mol.TriggeredBy)
               .IsRequired()
               .HasMaxLength(100);

        // Configure AdditionalData property as owned entity type
        builder.OwnsOne(mol => mol.AdditionalData, eventData =>
        {
            eventData.Property(ed => ed.RecipeRef).HasColumnName("RecipeRef");
            eventData.Property(ed => ed.EventDataType)
                    .HasColumnName("EventDataType")
                    .HasMaxLength(50)
                    .HasConversion<string>();
            eventData.Property(ed => ed.CustomData)
                    .HasColumnName("CustomData")
                    .HasMaxLength(4000);
                    
            // Configure Temperature as owned entity
            eventData.OwnsOne(ed => ed.Temperature, temp =>
            {
                temp.Property(t => t.Value)
                    .HasColumnName("Temperature")
                    .HasPrecision(18, 2);  // Specify precision and scale for decimal
                temp.Property(t => t.Unit)
                    .HasColumnName("TemperatureUnit")
                    .HasConversion<string>();
            });
        });

        // Configure IsAcknowledged property: default value is false
        builder.Property(mol => mol.IsAcknowledged)
               .HasDefaultValue(false);

        // Configure AcknowledgedAt property: optional
        builder.Property(mol => mol.AcknowledgedAt);

        // Configure AcknowledgedBy property: optional, max length 100
        builder.Property(mol => mol.AcknowledgedBy)
               .HasMaxLength(100);

        // Configure relationships
        builder.HasOne(mol => mol.Machine)
               .WithMany(m => m.OperationLogs)
               .HasForeignKey(mol => mol.MachineRef)
               .OnDelete(DeleteBehavior.Cascade);
               
        // Create indexes for common query patterns
        builder.HasIndex(mol => mol.LogTime);
        builder.HasIndex(mol => new { mol.MachineRef, mol.LogTime });
        builder.HasIndex(mol => new { mol.EventType, mol.Severity });
    }
}