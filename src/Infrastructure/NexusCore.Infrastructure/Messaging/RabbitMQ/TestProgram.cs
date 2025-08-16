using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ
{
    /// <summary>
    /// Test program for RabbitMQ machine messaging.
    /// </summary>
    public class TestProgram
    {
        /// <summary>
        /// Entry point for the test program.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public static async Task<int> Main()
        {
            try
            {
                // Configure services
                var serviceProvider = ConfigureServices();
                
                // Create and run the demo
                var demo = RabbitMQDemo.CreateFromServiceProvider(serviceProvider);
                await demo.RunDemoAsync();
                
                return 0; // Success
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 1; // Error
            }
        }

        private static IServiceProvider ConfigureServices()
        {
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
                
            // Create service collection
            var services = new ServiceCollection();
            
            // Add logging
            services.AddLogging(builder =>
            {
                builder.AddSimpleConsole(options =>
                {
                    options.IncludeScopes = true;
                    options.SingleLine = true;
                    options.TimestampFormat = "HH:mm:ss ";
                });
                builder.SetMinimumLevel(LogLevel.Debug);
            });
            
            // Add RabbitMQ services
            services.AddRabbitMQServices(configuration);
            
            // Build service provider
            return services.BuildServiceProvider();
        }
    }
}