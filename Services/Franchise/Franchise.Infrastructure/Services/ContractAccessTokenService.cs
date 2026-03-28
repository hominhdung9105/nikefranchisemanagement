using System.Text.Json;
using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Settings;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;

namespace Franchise.Infrastructure.Services;

public class ContractAccessTokenService : IContractAccessTokenService
{
    private const string Purpose = "guest-contract-access";
    private readonly IDataProtector _protector;
    private readonly EmailSettings _settings;

    public ContractAccessTokenService(
        IDataProtectionProvider dataProtectionProvider,
        IOptions<EmailSettings> emailOptions)
    {
        _protector = dataProtectionProvider.CreateProtector("Franchise.ContractAccessToken.v1");
        _settings = emailOptions.Value;
    }

    public string GenerateContractAccessToken(Guid contractId)
    {
        var payload = new ContractAccessTokenPayload
        {
            ContractId = contractId,
            Purpose = Purpose,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(_settings.ContractAccessTokenHours)
        };

        var json = JsonSerializer.Serialize(payload);
        return _protector.Protect(json);
    }

    public bool TryValidateContractAccessToken(string token, Guid contractId)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<ContractAccessTokenPayload>(json);

            return payload != null &&
                   payload.ContractId == contractId &&
                   payload.Purpose == Purpose &&
                   payload.ExpiresAtUtc > DateTime.UtcNow;
        }
        catch
        {
            return false;
        }
    }

    private sealed class ContractAccessTokenPayload
    {
        public Guid ContractId { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
