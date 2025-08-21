using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NexusCore.Query.Abstractions.Cache;
using Scrutor;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
    
namespace NexusCore.Query;

/// <summary>
/// Provides extension methods for registering application services,
/// including query handlers and read-only repositories.
/// </summary>
[ExcludeFromCodeCoverage]
public static class ConfigureServices
{
    /// <summary>
    /// Registers MediatR query handlers, pipeline behaviors (e.g., caching),
    /// and validators from the current assembly.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddQueryHandlers(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register MediatR handlers and pipeline behaviors
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(assembly);

            // Add caching pipeline behavior
            cfg.AddOpenBehavior(typeof(CachingBehavior<,>));
        });

        // Add distributed cache (default in-memory, can be replaced with Redis)
        services.AddDistributedMemoryCache();

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }

    /// <summary>
    /// Registers read-only repositories following the convention:
    /// classes ending with 'ReadOnlyRepository' are registered automatically
    /// with their matching interfaces.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddReadOnlyRepositories(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(Assembly.GetExecutingAssembly())
            .AddClasses(classes => classes.Where(c => c.Name.EndsWith("ReadOnlyRepository")), publicOnly: false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsMatchingInterface()
            .AsSelf()
            .WithScopedLifetime());

        return services;
    }
}