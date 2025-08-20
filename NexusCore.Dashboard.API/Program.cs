using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusCore.Application.Common.Behaviors;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Dashboard.API.Services;
using NexusCore.Infrastructure.Data;
using NexusCore.Infrastructure.Messaging.RabbitMQ;
using NexusCore.Infrastructure.MTI;
using NexusCore.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add database context
builder.Services.AddDbContext<NexusCoreDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// Register IApplicationDbContext
builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<NexusCoreDbContext>());

// Add Repository Pattern
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add MediatR with CQRS
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.Load("NexusCore.Application"));
    // Temporarily disable behaviors due to MediatR version compatibility
    // cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    // cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.Load("NexusCore.Application"));

// Add application services
builder.Services.AddScoped<IMachineTelemetryService, MachineTelemetryService>();

// Add RabbitMQ Machine Service
builder.Services.AddSingleton<NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQMachineService>();

// Add RabbitMQ Connection Validator
builder.Services.AddSingleton<NexusCore.Infrastructure.Messaging.RabbitMQ.IRabbitMQConnectionValidator>(provider =>
{
    var rabbitMQService = provider.GetRequiredService<NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQMachineService>();
    var logger = provider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQConnectionValidator>>();

    // Create a connection from RabbitMQ service (we'll need to expose this)
    // For now, we'll create a simple implementation
    return new NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQConnectionValidator(
        rabbitMQService.GetConnection(), logger);
});

// Add Machine Connectivity Service
builder.Services.AddSingleton<NexusCore.Application.Common.Interfaces.IMachineConnectivityService>(provider =>
{
    var connectionValidator = provider.GetRequiredService<NexusCore.Infrastructure.Messaging.RabbitMQ.IRabbitMQConnectionValidator>();
    var logger = provider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQMachineConnectivityService>>();

    return new NexusCore.Infrastructure.Messaging.RabbitMQ.RabbitMQMachineConnectivityService(
        connectionValidator, logger);
});

// Add Background Services
builder.Services.AddHostedService<NexusCore.Infrastructure.Messaging.RabbitMQ.MachineResponseBackgroundService>();

// Add Message-Triggered Registration Service
builder.Services.AddSingleton<NexusCore.Infrastructure.Messaging.RabbitMQ.MessageTriggeredRegistrationService>();
builder.Services.AddHostedService<NexusCore.Infrastructure.Messaging.RabbitMQ.MessageTriggeredRegistrationService>(provider =>
    provider.GetRequiredService<NexusCore.Infrastructure.Messaging.RabbitMQ.MessageTriggeredRegistrationService>());

// Add MTI Service
builder.Services.AddSingleton<IMTIService, MTIService>();

// Add Machine Messaging Service
builder.Services.AddScoped<IMachineMessagingService, NexusCore.Infrastructure.Messaging.MachineMessagingService>();

// Add RabbitMQ services
builder.Services.AddRabbitMQServices(builder.Configuration);

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<NexusCore.Infrastructure.HealthChecks.RabbitMQHealthCheck>("rabbitmq")
    .AddSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."),
        name: "sqlserver",
        tags: new[] { "database" });

// Add Health Check UI (optional - for monitoring dashboard)
builder.Services.AddHealthChecksUI(opt =>
{
    opt.SetEvaluationTimeInSeconds(30); // Check every 30 seconds
    opt.MaximumHistoryEntriesPerEndpoint(60); // Keep 60 entries per endpoint
    opt.SetApiMaxActiveRequests(1);
    opt.AddHealthCheckEndpoint("NexusCore API", "/health");
}).AddInMemoryStorage();

// Add API documentation
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "NexusCore API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Map Health Check endpoints
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(x => new
            {
                name = x.Key,
                status = x.Value.Status.ToString(),
                exception = x.Value.Exception?.Message,
                duration = x.Value.Duration.ToString(),
                data = x.Value.Data
            }),
            totalDuration = report.TotalDuration.ToString()
        };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
});

// Map detailed health checks for different components
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false
});

// Map Health Check UI (optional monitoring dashboard)
app.MapHealthChecksUI(options =>
{
    options.UIPath = "/health-ui";
    options.ApiPath = "/health-ui-api";
});

app.Run();