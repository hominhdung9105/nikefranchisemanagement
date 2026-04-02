using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Shared.Common.Security;

namespace Shared.Common.Extensions;

public static class InternalApiExtensions
{
    public static string GetInternalApiKey(this IConfiguration configuration)
        => configuration[InternalApiConstants.ConfigPath] ?? InternalApiConstants.DefaultKey;

    public static void AddInternalApiKeyHeader(this HttpClient client, IConfiguration configuration)
    {
        var key = configuration.GetInternalApiKey();
        client.DefaultRequestHeaders.Remove(InternalApiConstants.HeaderName);
        client.DefaultRequestHeaders.Add(InternalApiConstants.HeaderName, key);
    }

    public static bool HasValidInternalApiKey(this HttpRequest request, IConfiguration configuration)
    {
        if (!request.Headers.TryGetValue(InternalApiConstants.HeaderName, out var headerValue))
        {
            return false;
        }

        return string.Equals(
            headerValue.ToString(),
            configuration.GetInternalApiKey(),
            StringComparison.Ordinal);
    }
}
