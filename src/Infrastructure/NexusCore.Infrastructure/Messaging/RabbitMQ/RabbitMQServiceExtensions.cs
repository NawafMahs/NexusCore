using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ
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
            
            return services;
        }
    }
}