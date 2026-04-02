using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Shared.Common.Security;

namespace Shared.Common.Extensions;

public static class InternalApiExtensions
{
    public static string GetRequiredInternalApiKey(this IConfiguration configuration)
    {
        var key = configuration[InternalApiConstants.ConfigPath];
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException($"Missing required configuration '{InternalApiConstants.ConfigPath}'.");

        return key;
    }

    public static void AddInternalApiKeyHeader(this HttpClient client, IConfiguration configuration)
    {
        var key = configuration.GetRequiredInternalApiKey();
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
            configuration.GetRequiredInternalApiKey(),
            StringComparison.Ordinal);
    }
}
