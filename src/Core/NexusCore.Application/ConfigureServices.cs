using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NexusCore.Application;

/// <summary>
/// Provides extension methods to register application services, command handlers, 
/// and other dependencies in the dependency injection container.
/// Supports automatic registration based on naming conventions.
/// </summary>
[ExcludeFromCodeCoverage]
public static class ConfigureServices
{
    #region Command Handlers & Mediator

    /// <summary>
    /// Registers MediatR command handlers and FluentValidation validators
    /// from the current assembly into the DI container.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddCommandHandlers(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Register all validators in the assembly
        services.AddValidatorsFromAssembly(assembly);

        // Register MediatR handlers (commands, queries, notifications)
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assembly));

        return services;
    }

    #endregion

    #region Application Services

    /// <summary>
    /// Registers application services based on the naming convention:
    /// classes ending with 'Service' are automatically registered with
    /// their matching interfaces.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        RegisterBySuffix(
            services: services,
            assembly: Assembly.GetExecutingAssembly(),
            suffix: "Service"
        );

        return services;
    }

    #endregion

    #region Private Helper Methods

    /// <summary>
    /// Scans the specified assembly and registers all classes matching a naming suffix
    /// in the DI container, mapping them to their matching interfaces.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <param name="assembly">The assembly to scan for classes.</param>
    /// <param name="suffix">The class name suffix to filter classes by.</param>
    private static void RegisterBySuffix(IServiceCollection services, Assembly assembly, string suffix)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));
        if (assembly is null) throw new ArgumentNullException(nameof(assembly));
        if (string.IsNullOrWhiteSpace(suffix)) throw new ArgumentException("Suffix must be provided.", nameof(suffix));

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes
                .Where(c => c.Name.EndsWith(suffix)),
                publicOnly: false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsMatchingInterface()
            .AsSelf()
            .WithScopedLifetime()
        );
    }

    #endregion
}