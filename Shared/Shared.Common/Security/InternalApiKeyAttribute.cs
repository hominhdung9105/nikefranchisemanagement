using Microsoft.AspNetCore.Mvc;

namespace Shared.Common.Security;

public sealed class InternalApiKeyAttribute : TypeFilterAttribute
{
    public InternalApiKeyAttribute() : base(typeof(InternalApiKeyFilter))
    {
    }
}
