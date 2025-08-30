using FluentValidation;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using NexusCore.Application;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Dashboard.API.Services;
using NexusCore.Infrastructure;
using NexusCore.Infrastructure.Messaging.RabbitMQ;
using NexusCore.Infrastructure.MTI;
using NexusCore.Infrastructure.Repositories;
using NexusCore.Query;
using System.Reflection;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// Add database context with environment variable override support
var connectionString = Environment.GetEnvironmentVariable("NEXUSCORE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

// Remove factory to avoid root provider scope issues; use scoped DbContext

// Register IApplicationDbContext
builder.Services
    .AddInfrastrucure()
    .AddQueryHandlers()
    .AddCommandHandlers()
    .AddReadOnlyRepositories()
    .AddWriteOnlyRepositories();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));

//builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());



// Add MediatR with CQRS
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.Load("NexusCore.Application"));
    cfg.RegisterServicesFromAssembly(Assembly.Load("NexusCore.Query"));
    // Temporarily disable behaviors due to MediatR version compatibility
    // cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    // cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.Load("NexusCore.Application"));

// Add Application Services (includes services like IBrancheCreateService)
builder.Services.AddApplicationServices();

// Add application services
builder.Services.AddScoped<IMachineTelemetryService, MachineTelemetryService>();
builder.Services.AddTransient<MachineRecipeResponseHandler>();

// Add RabbitMQ Machine Service
builder.Services.AddSingleton<RabbitMQMachineService>();

// Add RabbitMQ Connection Validator with lazy initialization
builder.Services.AddSingleton<IRabbitMQConnectionValidator>(provider =>
{
    var rabbitMQService = provider.GetRequiredService<RabbitMQMachineService>();
    var logger = provider.GetRequiredService<ILogger<RabbitMQConnectionValidator>>();

    // Create validator that will get connection when needed, not during registration
    return new RabbitMQConnectionValidator(
        () => rabbitMQService.GetConnection(), logger);
});

// Add Machine Connectivity Service
builder.Services.AddSingleton<IMachineConnectivityService>(provider =>
{
    var connectionValidator = provider.GetRequiredService<IRabbitMQConnectionValidator>();
    var logger = provider.GetRequiredService<ILogger<RabbitMQMachineConnectivityService>>();

    return new RabbitMQMachineConnectivityService(
        connectionValidator, logger);
});

// Add Background Services
builder.Services.AddHostedService<MachineResponseBackgroundService>();

// Note: MachineResponseConsumerService removed - now only on-demand consumption

// Add Message-Triggered Registration Service
builder.Services.AddSingleton<MessageTriggeredRegistrationService>();
builder.Services.AddHostedService<MessageTriggeredRegistrationService>(provider =>
    provider.GetRequiredService<MessageTriggeredRegistrationService>());

// Add MTI Service
builder.Services.AddSingleton<IMTIService, MTIService>();

// Add Machine Messaging Service
builder.Services.AddScoped<IMachineMessagingService, NexusCore.Infrastructure.Messaging.MachineMessagingService>();

// Add Recipe Messaging Service
builder.Services.AddScoped<IRecipeMessagingService, RabbitMQRecipeMessagingService>();

// Add RabbitMQ services
builder.Services.AddRabbitMQServices(builder.Configuration);

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<NexusCore.Infrastructure.HealthChecks.RabbitMQHealthCheck>("rabbitmq");

// Add SQL Server health check only if connection string is available
if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddHealthChecks()
        .AddSqlServer(
        connectionString,
        name: "sqlserver",
        tags: new[] { "database", "ready" },
        failureStatus: HealthStatus.Degraded);
}

// Add Health Check UI (optional - for monitoring dashboard)
builder.Services.AddHealthChecksUI(opt =>
{
    opt.SetEvaluationTimeInSeconds(30); // Check every 30 seconds
    opt.MaximumHistoryEntriesPerEndpoint(60); // Keep 60 entries per endpoint
    opt.SetApiMaxActiveRequests(1);
    // Remove self-monitoring to prevent connection loops
    // opt.AddHealthCheckEndpoint("NexusCore API", "/health");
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

// Add Database Initializer as a hosted service to create DB and seed data
builder.Services.AddHostedService<NexusCore.Infrastructure.Data.DatabaseInitializer>();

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
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// إضافة دعم Areas
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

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