using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Common.Exceptions;

namespace Shared.Common.Middlewares;

public class GlobalResponseMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalResponseMiddleware> _logger;

    public GlobalResponseMiddleware(RequestDelegate next, ILogger<GlobalResponseMiddleware> logger)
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
            _logger.LogWarning(ex, "ApiException handled with status {HttpStatus} and code {CustomCode}", ex.HttpStatus, ex.CustomCode);
            await WriteErrorAsync(context, ex.HttpStatus, ex.CustomCode, ex.Message);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Invalid JSON payload");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, 4000, "Invalid JSON payload.");
        }
        catch (BadHttpRequestException ex)
        {
            _logger.LogWarning(ex, "Malformed HTTP request");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, 4001, "Malformed request payload.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int httpStatus, int customCode, string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = httpStatus;
        context.Response.ContentType = "application/json";

        var payload = new ApiResponse<object>
        {
            Succeeded = false,
            Message = message,
            Data = new
            {
                HttpStatus = httpStatus,
                CustomCode = customCode
            }
        };

        await context.Response.WriteAsJsonAsync(payload);
    }

    private sealed class ApiResponse<T>
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
