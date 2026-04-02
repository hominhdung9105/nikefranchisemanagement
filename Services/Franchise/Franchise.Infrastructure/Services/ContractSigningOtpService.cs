using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Franchise.Infrastructure.Services;

public class ContractSigningOtpService : IContractSigningOtpService
{
    private readonly PasswordHasher<FranchiseContract> _passwordHasher = new();

    public string GenerateOtpCode()
    {
        return Random.Shared.Next(0, 1_000_000).ToString("D6");
    }

    public string HashOtpCode(FranchiseContract contract, string otpCode)
    {
        return _passwordHasher.HashPassword(contract, otpCode);
    }

    public bool VerifyOtpCode(FranchiseContract contract, string otpCode, string hashedOtp)
    {
        return _passwordHasher.VerifyHashedPassword(contract, hashedOtp, otpCode) != PasswordVerificationResult.Failed;
    }
}
