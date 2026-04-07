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
        _next   = next;
        _logger = logger;
    }

    //middleware
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiException ex)
        {
            var attr = ex.Error.GetAttr();
            _logger.LogWarning(ex, "ApiException [{Code}] {Message}", attr.Code, attr.Message);
            await WriteErrorAsync(context, attr.HttpStatus, attr.Code, attr.Message);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Invalid JSON payload");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest,
                ResponseError.InvalidJsonFormat.GetAttr().Code,
                ResponseError.InvalidJsonFormat.GetAttr().Message);
        }
        catch (BadHttpRequestException ex)
        {
            _logger.LogWarning(ex, "Malformed HTTP request");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, 2000, "Malformed request payload.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            var error = ResponseError.InternalError.GetAttr();
            await WriteErrorAsync(context, error.HttpStatus, error.Code, error.Message);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int httpStatus, int code, string message)
    {
        if (context.Response.HasStarted) return;

        context.Response.Clear();
        context.Response.StatusCode  = httpStatus;
        context.Response.ContentType = "application/json";

        var payload = new ApiResponse<object>
        {
            Succeeded = false,
            Code      = code,
            Message   = message,
            // Data      = new { HttpStatus = httpStatus, ErrorCode = code }
        };

        await context.Response.WriteAsJsonAsync(payload);
    }
}
