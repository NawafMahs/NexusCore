using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NexusCore.Domain.Common.Interfaces;
using NexusCore.Domain.Common;

using NexusCore.Messaging.RabbitMQ.Abstractions;

namespace NexusCore.Messaging.RabbitMQ
{
    /// <summary>
    /// Extension methods for registering RabbitMQ services.
    /// </summary>
    public static class RabbitMQServiceExtensions
    {
        /// <summary>
        /// Adds RabbitMQ services to the service collection.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>The service collection.</returns>
        public static IServiceCollection AddRabbitMQServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Add RabbitMQ options
            services.Configure<RabbitMQOptions>(options =>
            {
                configuration.GetSection("RabbitMQ").Bind(options);
            });
                
            // Register the RabbitMQ connection factory as a singleton
            services.AddSingleton<RabbitMQConnectionFactory>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<RabbitMQOptions>>().Value;
                var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<RabbitMQConnectionFactory>>();
                return new RabbitMQConnectionFactory(options, logger);
            });
            
            // Register the RabbitMQ service as the implementation of IMessageService
            services.AddSingleton<IMessageService, RabbitMQService>();
            
            // Register the machine messaging service
            services.AddSingleton<MachineMessagingService>();

            // Register the Recipe-Machine integration service
            services.AddScoped<IRecipeMachineIntegrationService, RecipeMachineIntegrationService>();

            return services;
        }

        /// <summary>
        /// Adds enhanced RabbitMQ services with DDD support to the service collection.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>The service collection.</returns>
        public static IServiceCollection AddEnhancedRabbitMQ(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Add basic RabbitMQ services first
            services.AddRabbitMQServices(configuration);

            // Register the enhanced message broker
            services.AddSingleton<IMessageBroker, RabbitMQMessageBroker>();

            // Register the enhanced event bus
            services.AddSingleton<IEventBus, RabbitMQEventBus>();

            // Register domain and integration event publishers
            services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();
            services.AddScoped<IIntegrationEventPublisher, IntegrationEventPublisher>();

            return services;
        }

        /// <summary>
        /// Adds Recipe-Machine integration services with enhanced RabbitMQ messaging.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>The service collection.</returns>
        public static IServiceCollection AddRecipeMachineIntegration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Add enhanced RabbitMQ services
            services.AddEnhancedRabbitMQ(configuration);

            // Recipe-Machine integration services are automatically registered via Scrutor
            // based on naming conventions in the Application layer

            return services;
        }

        /// <summary>
        /// Adds domain event handling services.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddDomainEventHandling(this IServiceCollection services)
        {
            // Domain event publishers are already registered in AddEnhancedRabbitMQ
            // This method can be used for additional domain event configuration

            return services;
        }
    }
}
