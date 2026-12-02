using System.Diagnostics;

namespace TmsApi.Api.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Generate a short correlation ID for this request
        var correlationId = Guid.NewGuid().ToString("N")[..8];

        // Add correlation ID to response header BEFORE calling next
        // (must be before next — once response starts, headers are locked)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // Start timing
        var sw = Stopwatch.StartNew();

        // Log the incoming request
        _logger.LogInformation(
            "Request {Method} {Path} CorrelationId:{CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            correlationId);

        // Pass control to next middleware
        await _next(context);

        // After response comes back — log completion
        sw.Stop();
        _logger.LogInformation(
            "Response {StatusCode} {Method} {Path} {ElapsedMs}ms CorrelationId:{CorrelationId}",
            context.Response.StatusCode,
            context.Request.Method,
            context.Request.Path,
            sw.ElapsedMilliseconds,
            correlationId);
    }
}