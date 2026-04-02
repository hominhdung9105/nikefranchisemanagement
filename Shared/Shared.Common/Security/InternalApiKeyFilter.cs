using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Shared.Common.Extensions;
using Shared.Common.Exceptions;

namespace Shared.Common.Security;

public class InternalApiKeyFilter(IConfiguration configuration) : IAsyncAuthorizationFilter
{
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        try
        {
            if (context.HttpContext.Request.HasValidInternalApiKey(configuration))
            {
                return Task.CompletedTask;
            }
        }
        catch (InvalidOperationException ex)
        {
            var error = ResponseError.InternalError.GetAttr();
            context.Result = new ObjectResult(new ApiResponse<object>
            {
                Succeeded = false,
                Code = error.Code,
                Message = ex.Message
            })
            {
                StatusCode = error.HttpStatus
            };

            return Task.CompletedTask;
        }

        var errorForbidden = ResponseError.Forbidden.GetAttr();
        context.Result = new ObjectResult(new ApiResponse<object>
        {
            Succeeded = false,
            Code = errorForbidden.Code,
            Message = errorForbidden.Message
        })
        {
            StatusCode = errorForbidden.HttpStatus
        };

        return Task.CompletedTask;
    }
}
