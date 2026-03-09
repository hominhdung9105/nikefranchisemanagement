using System.Text.Json;
using IAM.Application.Exceptions;

namespace IAM.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            catch (ApiException ex)
            {
                _logger.LogWarning(ex, "Business exception: {ErrorCode}", ex.ErrorCode);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = ex.StatusCode;

                var payload = new
                {
                    errorType = "BusinessError",
                    code = ex.ErrorCode,
                    message = ex.Message,
                    statusCode = ex.StatusCode
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var payload = new
                {
                    errorType = "InternalServerError",
                    code = ResponseError.InternalServerError.Code,
                    message = ResponseError.InternalServerError.Message,
                    statusCode = StatusCodes.Status500InternalServerError
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}
