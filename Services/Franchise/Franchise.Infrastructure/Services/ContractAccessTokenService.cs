using System.Text.Json;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.DataProtection;

namespace Franchise.Infrastructure.Services;

public class ContractAccessTokenService : IContractAccessTokenService
{
    private const string AccessPurpose = "guest-contract-access";
    private const string VerificationPurpose = "guest-contract-signing-verification";
    private readonly IDataProtector _protector;

    public ContractAccessTokenService(IDataProtectionProvider dataProtectionProvider)
    {
        _protector = dataProtectionProvider.CreateProtector("Franchise.ContractAccessToken.v1");
    }

    public string GenerateContractAccessToken(Guid contractId, Guid signingTokenId, DateTime expiresAtUtc)
    {
        var payload = new ContractAccessTokenPayload
        {
            ContractId = contractId,
            SigningTokenId = signingTokenId,
            Purpose = AccessPurpose,
            ExpiresAtUtc = expiresAtUtc
        };

        var json = JsonSerializer.Serialize(payload);
        return _protector.Protect(json);
    }

    public bool TryValidateContractAccessToken(string token, Guid contractId, Guid signingTokenId, DateTime expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<ContractAccessTokenPayload>(json);

            return payload != null &&
                   payload.ContractId == contractId &&
                   payload.SigningTokenId == signingTokenId &&
                   payload.Purpose == AccessPurpose &&
                   payload.ExpiresAtUtc == expiresAtUtc &&
                   payload.ExpiresAtUtc > DateTime.UtcNow;
        }
        catch
        {
            return false;
        }
    }

    public string GenerateSigningVerificationToken(Guid contractId, Guid signingTokenId, Guid verificationId, DateTime expiresAtUtc)
    {
        var payload = new ContractAccessTokenPayload
        {
            ContractId = contractId,
            SigningTokenId = signingTokenId,
            VerificationId = verificationId,
            Purpose = VerificationPurpose,
            ExpiresAtUtc = expiresAtUtc
        };

        var json = JsonSerializer.Serialize(payload);
        return _protector.Protect(json);
    }

    public bool TryValidateSigningVerificationToken(string token, Guid contractId, Guid signingTokenId, Guid verificationId, DateTime expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<ContractAccessTokenPayload>(json);

            return payload != null &&
                   payload.ContractId == contractId &&
                   payload.SigningTokenId == signingTokenId &&
                   payload.VerificationId == verificationId &&
                   payload.Purpose == VerificationPurpose &&
                   payload.ExpiresAtUtc == expiresAtUtc &&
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
        public Guid SigningTokenId { get; set; }
        public Guid? VerificationId { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
