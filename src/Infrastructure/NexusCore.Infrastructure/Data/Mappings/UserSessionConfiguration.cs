namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Users.Entities;

/// <summary>
/// Entity Framework Core configuration for the <see cref="UserSession"/> entity.
/// </summary>
public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="UserSession"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="UserSession"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        // Map entity to "UserSessions" table
        builder.ToTable("UserSessions");

        // Configure IpAddress property: required, max length 50
        builder.Property(s => s.IpAddress)
               .IsRequired()
               .HasMaxLength(50);

        // Configure UserAgent property: optional, max length 500
        builder.Property(s => s.UserAgent)
               .HasMaxLength(500);

        // Configure CreatedAt property: required
        builder.Property(s => s.CreatedAt)
               .IsRequired();

        // Configure LastAccessedAt property: required
        builder.Property(s => s.LastAccessedAt)
               .IsRequired();

        // Configure ExpiresAt property: required
        builder.Property(s => s.ExpiresAt)
               .IsRequired();

        // Configure IsActive property: required
        builder.Property(s => s.IsActive)
               .IsRequired();

        // Configure TerminatedAt property: optional
        builder.Property(s => s.TerminatedAt);

        // Configure TerminationReason property: optional, max length 200
        builder.Property(s => s.TerminationReason)
               .HasMaxLength(200);

        // Configure SessionToken property: required, max length 100
        builder.Property(s => s.SessionToken)
               .IsRequired()
               .HasMaxLength(100);

        // Configure RefreshToken property: optional, max length 100
        builder.Property(s => s.RefreshToken)
               .HasMaxLength(100);

        // Ignore Metadata property as it can't be mapped directly
        builder.Ignore(s => s.Metadata);
        
        // Ignore User navigation property
        builder.Ignore(s => s.User);
    }
}













