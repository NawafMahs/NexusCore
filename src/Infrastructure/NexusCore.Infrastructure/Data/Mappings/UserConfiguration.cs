namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Users;

/// <summary>
/// Entity Framework Core configuration for the <see cref="User"/> entity.
/// Defines table mapping, property constraints, default values, and other schema-related rules.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="User"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="User"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Map entity to "Users" table
        builder.ToTable("Users");

        // Configure primary key
        builder.HasKey(u => u.Id);

        // Configure Username property: required, max length 50, unique
        builder.Property(u => u.Username)
               .IsRequired()
               .HasMaxLength(50);
        
        builder.HasIndex(u => u.Username)
               .IsUnique();

        // Configure Email property: required, max length 255
        builder.Property(u => u.Email)
               .IsRequired()
               .HasMaxLength(255);
               
        builder.HasIndex(u => u.Email)
               .IsUnique();

        // Configure FullName property: required, max length 100
        builder.Property(u => u.FullName)
               .IsRequired()
               .HasMaxLength(100);

        // Configure PhoneNumber property: optional, max length 20
        builder.Property(u => u.PhoneNumber)
               .HasMaxLength(20);

        // Configure Department property: optional, max length 100
        builder.Property(u => u.Department)
               .HasMaxLength(100);

        // Configure JobTitle property: optional, max length 100
        builder.Property(u => u.JobTitle)
               .HasMaxLength(100);

        // Configure EmployeeId property: optional, max length 50
        builder.Property(u => u.EmployeeId)
               .HasMaxLength(50);
               
        // Configure IsActive property: default value is true
        builder.Property(u => u.IsActive)
               .HasDefaultValue(true);
               
        // Configure IsLocked property: default value is false
        builder.Property(u => u.IsLocked)
               .HasDefaultValue(false);

        // Configure CreatedAt property: required, default value is current UTC date/time
        builder.Property(u => u.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()");

        // Configure LastModifiedAt property: optional
        builder.Property(u => u.LastModifiedAt);

        // Configure LastLoginAt property: optional
        builder.Property(u => u.LastLoginAt);

        // Configure FailedLoginAttempts property: default value is 0
        builder.Property(u => u.FailedLoginAttempts)
               .HasDefaultValue(0);

        // Configure ExpiresAt property: optional
        builder.Property(u => u.ExpiresAt);
        
        // Configure collection relationships
        builder.HasMany(u => u.Sessions)
               .WithOne()
               .HasForeignKey("UserId")
               .OnDelete(DeleteBehavior.Cascade);
               
        builder.HasMany(u => u.AuditLogs)
               .WithOne()
               .HasForeignKey("UserId")
               .OnDelete(DeleteBehavior.Cascade);
    }
}