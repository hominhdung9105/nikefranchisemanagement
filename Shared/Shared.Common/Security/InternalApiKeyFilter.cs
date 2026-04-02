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
        if (context.HttpContext.Request.HasValidInternalApiKey(configuration))
        {
            return Task.CompletedTask;
        }

        var error = ResponseError.Forbidden.GetAttr();
        context.Result = new ObjectResult(new ApiResponse<object>
        {
            Succeeded = false,
            Code = error.Code,
            Message = error.Message
        })
        {
            StatusCode = error.HttpStatus
        };

        return Task.CompletedTask;
    }
}
