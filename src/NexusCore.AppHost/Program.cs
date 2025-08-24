using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// Add SQL Server database
var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var nexusCoreDb = sqlServer.AddDatabase("nexuscore-db");

// Add RabbitMQ message broker with management UI
var rabbitMQ = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Add Redis cache
var redis = builder.AddRedis("redis")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Add Seq for centralized logging
var seq = builder.AddSeq("seq")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Add NexusCore Dashboard API with service dependencies
var dashboardApi = builder.AddProject<Projects.NexusCore_Dashboard_API>("nexuscore-dashboard-api")
    .WithReference(nexusCoreDb)
    .WithReference(rabbitMQ)
    .WithReference(redis)
    .WithReference(seq)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("Logging__Seq__ServerUrl", seq.GetEndpoint("http"))
    .WithReplicas(1);

// Configure health checks
dashboardApi.WithHealthCheck("/health");

// Add environment-specific configurations
if (builder.Environment.IsDevelopment())
{
    // Development-specific configurations
    dashboardApi.WithEnvironment("DetailedErrors", "true");
    dashboardApi.WithEnvironment("Logging__LogLevel__Default", "Information");
    dashboardApi.WithEnvironment("Logging__LogLevel__Microsoft.AspNetCore", "Warning");
}

// Build and run the application
var app = builder.Build();

app.Run();
