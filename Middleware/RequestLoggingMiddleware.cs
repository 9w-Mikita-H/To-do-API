using System.Diagnostics;

namespace TodoApp.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Высокоточное измерение времени выполнения
        var stopwatch = Stopwatch.StartNew();

        // Логирование входящего запроса
        _logger.LogInformation("Incoming request: {method} {path}",
            context.Request.Method,
            context.Request.Path);

        await _next(context);

        stopwatch.Stop();

        // Логирование завершения запроса
        _logger.LogInformation("Completed {method} {path} in {ms} ms with status code {statusCode}",
            context.Request.Method,
            context.Request.Path,
            stopwatch.Elapsed.TotalMilliseconds,
            context.Response.StatusCode);
    }
}

// Класс расширения добавления middleware
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder) => builder.UseMiddleware<RequestLoggingMiddleware>();
}