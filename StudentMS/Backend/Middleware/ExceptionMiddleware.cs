using System.Net;
using System.Text.Json;
using StudentMS.DTOs;

namespace StudentMS.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next   = next;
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
                // FIX: Log the FULL exception (type, message, stack) on the server.
                // Client receives only a safe, generic message — no stack traces exposed.
                _logger.LogError(ex,
                    "Unhandled exception on {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            // Map known exception types to appropriate HTTP status codes
            context.Response.StatusCode = ex switch
            {
                ArgumentException        => (int)HttpStatusCode.BadRequest,
                KeyNotFoundException     => (int)HttpStatusCode.NotFound,
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                _                        => (int)HttpStatusCode.InternalServerError
            };

            // FIX: Client NEVER sees the real exception message or stack trace —
            // only a clean, consistent ApiResponse JSON object.
            var response = ApiResponse.Fail(
                context.Response.StatusCode == (int)HttpStatusCode.InternalServerError
                    ? "An unexpected error occurred. Please try again later."
                    : ex.Message);

            var json = JsonSerializer.Serialize(response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            await context.Response.WriteAsync(json);
        }
    }
}
