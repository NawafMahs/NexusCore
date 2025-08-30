using Microsoft.Extensions.DependencyInjection;
using NexusCore.Core.SharedKernel;
using NexusCore.Infrastructure.Data;
using Scrutor;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NexusCore.Infrastructure;

/// <summary>
/// Provides extension methods to register repositories in the dependency injection container.
/// Supports automatic registration for read-only and write-only repositories based on naming conventions.
/// </summary>
[ExcludeFromCodeCoverage]
public static class ConfigureServices
{


    public static IServiceCollection AddInfrastrucure(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DataSeeder>();
        return services;
    }


    /// <summary>
    /// Registers all write-only repositories in the DI container.
    /// Only classes ending with 'WriteOnlyRepository' will be registered automatically
    /// and mapped to their matching interfaces.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddWriteOnlyRepositories(this IServiceCollection services)
    {
        RegisterRepositories(
            services,
            assembly: Assembly.GetExecutingAssembly(),
            suffix: "WriteOnlyRepository"
        );

        return services;
    }

    /// <summary>
    /// Registers all read-only repositories in the DI container.
    /// Only classes ending with 'ReadOnlyRepository' will be registered automatically
    /// and mapped to their matching interfaces.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddReadOnlyRepositories(this IServiceCollection services)
    {
        RegisterRepositories(
            services,
            assembly: Assembly.GetExecutingAssembly(),
            suffix: "ReadOnlyRepository"
        );

        return services;
    }

    /// <summary>
    /// Helper method to scan the specified assembly and register repositories
    /// following the naming convention in the DI container.
    /// </summary>
    /// <param name="services">The DI service collection.</param>
    /// <param name="assembly">The assembly to scan for repository classes.</param>
    /// <param name="suffix">The class name suffix used to identify repository classes.</param>
    private static void RegisterRepositories(IServiceCollection services, Assembly assembly, string suffix)
    {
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
}
