namespace NexusCore.Infrastructure.Data.Mappings;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Domain.Common;

/// <summary>
/// Entity Framework Core configuration for the <see cref="AggregateRoot"/> entity.
/// </summary>
public class AggregateRootConfiguration : IEntityTypeConfiguration<AggregateRoot>
{
    /// <summary>
    /// Configures the database mapping for the <see cref="AggregateRoot"/> entity.
    /// </summary>
    /// <param name="builder">
    /// The <see cref="EntityTypeBuilder{TEntity}"/> used to configure the <see cref="AggregateRoot"/> entity.
    /// </param>
    public void Configure(EntityTypeBuilder<AggregateRoot> builder)
    {
        // Ignore DomainEvents property as it can't be mapped directly
        builder.Ignore(e => e.DomainEvents);
    }
}













