using System.Net;
using System.Text.Json;
using Serilog;

namespace StudentManagementSystem.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            Log.Error(exception, "An error occurred: {Message}", exception.Message);

            var response = context.Response;
            response.ContentType = "application/json";

            var apiResponse = new
            {
                Success = false,
                Message = exception switch
                {
                    KeyNotFoundException => "Resource not found",
                    ArgumentException => "Invalid input provided",
                    UnauthorizedAccessException => "Unauthorized access",
                    _ => "Internal server error"
                },
                Detail = exception.Message,
                StatusCode = exception switch
                {
                    KeyNotFoundException => (int)HttpStatusCode.NotFound,
                    ArgumentException => (int)HttpStatusCode.BadRequest,
                    UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                    _ => (int)HttpStatusCode.InternalServerError
                }
            };

            response.StatusCode = apiResponse.StatusCode;
            await response.WriteAsync(JsonSerializer.Serialize(apiResponse));
        }
    }
}