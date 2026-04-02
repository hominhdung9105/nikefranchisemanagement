namespace Franchise.Application.Interface.Services;

public interface IContractAccessTokenService
{
    string GenerateContractAccessToken(Guid contractId, Guid signingTokenId, DateTime expiresAtUtc);
    bool TryValidateContractAccessToken(string token, Guid contractId, Guid signingTokenId, DateTime expiresAtUtc);
    string GenerateSigningVerificationToken(Guid contractId, Guid signingTokenId, Guid verificationId, DateTime expiresAtUtc);
    bool TryValidateSigningVerificationToken(string token, Guid contractId, Guid signingTokenId, Guid verificationId, DateTime expiresAtUtc);
}
