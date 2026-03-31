namespace Franchise.Application.Interface.Services;

public interface IContractAccessTokenService
{
    string GenerateContractAccessToken(Guid contractId, Guid signingTokenId, DateTime expiresAtUtc);
    bool TryValidateContractAccessToken(string token, Guid contractId, Guid signingTokenId, DateTime expiresAtUtc);
}
