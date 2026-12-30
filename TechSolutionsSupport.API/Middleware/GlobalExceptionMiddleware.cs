using System.Text.Json;

namespace TechSolutionsSupport.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next,
                                    ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // Log actual exception
            _logger.LogError(
                ex,
                "An unexpected error occurred while processing the request."
            );

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "Something went wrong. Try again later."
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response)
            );
        }

    }
}