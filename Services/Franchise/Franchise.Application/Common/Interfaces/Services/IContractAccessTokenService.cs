namespace Franchise.Application.Interface.Services;

public interface IContractAccessTokenService
{
    string GenerateContractAccessToken(Guid contractId);
    bool TryValidateContractAccessToken(string token, Guid contractId);
}
