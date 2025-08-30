using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Sockets;

namespace NexusCore.Infrastructure.Data;

public class DatabaseInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseInitializer> _logger;
    private readonly IConfiguration _configuration;

    public DatabaseInitializer(IServiceProvider serviceProvider, ILogger<DatabaseInitializer> logger, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("🔧 Starting database initialization...");

            // Optional DB enable flag to skip in dev
            var dbEnabled = ResolveDbEnabled(_configuration);
            _logger.LogInformation("🔧 Database enabled: {Enabled}", dbEnabled);
            if (!dbEnabled)
            {
                _logger.LogWarning("Database is disabled by configuration. Skipping migrations.");
                return;
            }

            // Resolve and validate connection string host with fast DNS check
            var connectionString = Environment.GetEnvironmentVariable("NEXUSCORE_CONNECTION_STRING")
                ?? _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogWarning("No connection string found. Skipping migrations.");
                return;
            }

            var (host, port) = ParseSqlServerHostPort(connectionString);
            if (!string.IsNullOrEmpty(host))
            {
                try
                {
                    var dnsTask = Dns.GetHostAddressesAsync(host);
                    var timeoutTask = Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                    var completed = await Task.WhenAny(dnsTask, timeoutTask);
                    if (completed == timeoutTask)
                    {
                        throw new SocketException((int)SocketError.HostNotFound);
                    }
                    var addresses = await dnsTask;
                    if (addresses is null || addresses.Length == 0)
                    {
                        throw new InvalidOperationException($"Unable to resolve SQL host '{host}'.");
                    }
                    _logger.LogInformation("🌐 SQL host '{Host}' resolved to: {IPs}", host, string.Join(", ", addresses.Select(a => a.ToString())));
                }
                catch (Exception dnsEx)
                {
                    _logger.LogError(dnsEx, "❌ DNS resolution failed for SQL host '{Host}'. Skipping migrations.", host);
                    return;
                }
            }

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            _logger.LogInformation("📝 Applying database migrations...");
            await context.Database.MigrateAsync(cancellationToken);
            _logger.LogInformation("✅ Database migrations applied successfully");

            // Seed the database with initial data
            _logger.LogInformation("🌱 Starting database seeding...");
            try
            {
                var dataSeeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
                _logger.LogInformation("✅ DataSeeder service found successfully");
                
                await dataSeeder.SeedAsync();
                _logger.LogInformation("✅ Database seeding completed successfully");
            }
            catch (Exception seedingEx)
            {
                _logger.LogError(seedingEx, "❌ Error during database seeding: {Message}", seedingEx.Message);
                if (seedingEx.InnerException != null)
                {
                    _logger.LogError(seedingEx.InnerException, "🔍 Inner seeding exception: {Message}", seedingEx.InnerException.Message);
                }
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ An error occurred while initializing the database");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }


    static (string host, int? port) ParseSqlServerHostPort(string connectionString)
    {
        try
        {
            // Very simple parse: look for Data Source / Server / Address / Network Address
            var parts = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var kvp = part.Split('=', 2);
                if (kvp.Length != 2) continue;
                var key = kvp[0].Trim().ToLowerInvariant();
                var value = kvp[1].Trim();
                if (key is "data source" or "server" or "address" or "addr" or "network address")
                {
                    // Handle formats: host, host,port, host\\instance
                    if (value.Contains('\\'))
                    {
                        var host = value.Split('\\')[0];
                        return (host, null);
                    }
                    if (value.Contains(','))
                    {
                        var hp = value.Split(',');
                        if (hp.Length == 2 && int.TryParse(hp[1], out var p)) return (hp[0], p);
                        return (hp[0], null);
                    }
                    return (value, null);
                }
            }
        }
        catch { }
        return (string.Empty, null);
    }

    static bool ResolveDbEnabled(IConfiguration configuration)
    {
        var env = Environment.GetEnvironmentVariable("DB_ENABLED");
        if (!string.IsNullOrEmpty(env))
        {
            if (bool.TryParse(env, out var envBool)) return envBool;
            if (int.TryParse(env, out var envInt)) return envInt != 0;
            var lowered = env.ToLowerInvariant();
            if (lowered is "yes" or "y" or "on" or "true") return true;
            if (lowered is "no" or "n" or "off" or "false") return false;
        }
        var configValue = configuration["Database:Enabled"]; // optional
        if (!string.IsNullOrEmpty(configValue))
        {
            if (bool.TryParse(configValue, out var cfgBool)) return cfgBool;
            if (int.TryParse(configValue, out var cfgInt)) return cfgInt != 0;
        }
        return true;
    }
}