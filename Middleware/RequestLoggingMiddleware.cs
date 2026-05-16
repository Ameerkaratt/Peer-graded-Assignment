namespace UserManagementApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var start = DateTime.UtcNow;
        _logger.LogInformation("Incoming request: {Method} {Path}", context.Request.Method, context.Request.Path);

        await _next(context);

        var durationMs = (DateTime.UtcNow - start).TotalMilliseconds;
        _logger.LogInformation("Completed: {StatusCode} in {Duration}ms", context.Response.StatusCode, Math.Round(durationMs, 2));
    }
}
