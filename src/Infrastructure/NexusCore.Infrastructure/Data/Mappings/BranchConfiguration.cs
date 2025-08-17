namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Companies.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="Branch"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="Branch"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="Branch"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        // Map entity to "Branches" table
        builder.ToTable("Branches");

        // Configure Name property: required, max length 200
        builder.Property(b => b.Name)
               .IsRequired()
               .HasMaxLength(200);

        // Configure Address property: optional, max length 500
        builder.Property(b => b.Address)
               .HasMaxLength(500);

        // Configure PhoneNumber property: optional, max length 20
        builder.Property(b => b.PhoneNumber)
               .HasMaxLength(20);

        // Configure Email property: optional, max length 255
        builder.Property(b => b.Email)
               .HasMaxLength(255);

        // Configure IsActive property: default value is true
        builder.Property(b => b.IsActive)
               .HasDefaultValue(true);

        // Configure CreatedDate property: required, default value is current UTC date/time
        builder.Property(b => b.CreatedDate)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");
               
        // Configure relationship with Company to avoid multiple cascade paths
        builder.HasOne(b => b.Company)
               .WithMany(c => c.Branches)
               .HasForeignKey(b => b.CompanyRef)
               .OnDelete(DeleteBehavior.Restrict);
    }
}