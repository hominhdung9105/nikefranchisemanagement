using Franchise.Domain.Entities;

namespace Franchise.Application.Interface.Services;

public interface IContractSigningOtpService
{
    string GenerateOtpCode();
    string HashOtpCode(FranchiseContract contract, string otpCode);
    bool VerifyOtpCode(FranchiseContract contract, string otpCode, string hashedOtp);
}
