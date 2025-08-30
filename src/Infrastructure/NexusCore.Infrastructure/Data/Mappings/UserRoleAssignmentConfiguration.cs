namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Users.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="UserRoleAssignment"/> entity.
/// </summary>
public class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="UserRoleAssignment"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="UserRoleAssignment"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        // Map entity to "UserRoles" table
        builder.ToTable("UserRoles");

        // Configure Role property: required, max length 50
        builder.Property(r => r.Role)
               .IsRequired()
               .HasMaxLength(50);

        // Configure Description property: optional, max length 200
        builder.Property(r => r.Description)
               .HasMaxLength(200);

        // Configure AssignedAt property: required
        builder.Property(r => r.AssignedAt)
               .IsRequired();

        // Configure AssignedBy property: required, max length 100
        builder.Property(r => r.AssignedBy)
               .IsRequired()
               .HasMaxLength(100);

        // Configure IsActive property: required
        builder.Property(r => r.IsActive)
               .IsRequired();

        // Configure ExpiresAt property: optional
        builder.Property(r => r.ExpiresAt);

        // Ignore Metadata property as it can't be mapped directly
        builder.Ignore(r => r.Metadata);
        
        // Ignore User navigation property
        builder.Ignore(r => r.User);
    }
}













