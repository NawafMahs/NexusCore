namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Companies.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="Company"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="Company"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="Company"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        // Map entity to "Companies" table
        builder.ToTable("Companies");

        // Configure primary key
        builder.HasKey(c => c.Id);

        // Configure Name property: required, max length 200
        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(200);

        // Configure Address property: optional, max length 500
        builder.Property(c => c.Address)
               .HasMaxLength(500);

        // Configure PhoneNumber property: optional, max length 20
        builder.Property(c => c.PhoneNumber)
               .HasMaxLength(20);

        // Configure Email property: optional, max length 255
        builder.Property(c => c.Email)
               .HasMaxLength(255);

        // Configure IsActive property: default value is true
        builder.Property(c => c.IsActive)
               .HasDefaultValue(true);

        // Configure CreatedAt property: required, default value is current UTC date/time
        builder.Property(c => c.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");
               
        // Configure the relationship with branches
        builder.HasMany(c => c.Branches)
               .WithOne()
               .HasForeignKey("CompanyId")
               .OnDelete(DeleteBehavior.Cascade);
    }
}