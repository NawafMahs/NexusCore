using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Utilities;

namespace NexusCore.Application.Common.Behaviors;

/// <summary>
/// Pipeline behavior for logging request performance and details.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggingBehavior{TRequest, TResponse}"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(LogMessages.Application.RequestStarted, requestName);

        try
        {
            var response = await next();

            stopwatch.Stop();
            var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

            if (elapsedMilliseconds > 500) // Log slow requests
            {
                _logger.LogWarning(LogMessages.Application.RequestSlow, requestName, elapsedMilliseconds);
            }
            else
            {
                _logger.LogInformation(LogMessages.Application.RequestCompleted, requestName, elapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, LogMessages.Application.RequestFailed, requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
