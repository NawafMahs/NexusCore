namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Users.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="UserAuditLog"/> entity.
/// </summary>
public class UserAuditLogConfiguration : IEntityTypeConfiguration<UserAuditLog>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="UserAuditLog"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="UserAuditLog"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<UserAuditLog> builder)
    {
        // Map entity to "UserAuditLogs" table
        builder.ToTable("UserAuditLogs");

      
        // Configure Message property: required, max length 500
        builder.Property(a => a.Message)
               .IsRequired()
               .HasMaxLength(500);

        // Configure Category property: required, max length 100
        builder.Property(a => a.Category)
               .IsRequired()
               .HasMaxLength(100);

        // Configure Action property: required, max length 100
        builder.Property(a => a.Action)
               .IsRequired()
               .HasMaxLength(100);

        // Configure PerformedBy property: required, max length 100
        builder.Property(a => a.PerformedBy)
               .IsRequired()
               .HasMaxLength(100);

        // Configure PerformedAt property: required
        builder.Property(a => a.PerformedAt)
               .IsRequired();

        // Configure Details property: optional, max length 1000
        builder.Property(a => a.Details)
               .HasMaxLength(1000);

        // Configure IpAddress property: optional, max length 50
        builder.Property(a => a.IpAddress)
               .HasMaxLength(50);

        // Configure UserAgent property: optional, max length 500
        builder.Property(a => a.UserAgent)
               .HasMaxLength(500);

        // Configure Severity property: required, max length 20
        builder.Property(a => a.Severity)
               .IsRequired()
               .HasMaxLength(20);

        // Ignore Metadata property as it can't be mapped directly
        builder.Ignore(a => a.Metadata);


    }
}













