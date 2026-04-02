using IAM.Application.Common.Interfaces.Security;
using IAM.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace IAM.Infrastructure.Security;

public class EmailOtpService : IEmailOtpService
{
    private readonly PasswordHasher<EmailOtp> _passwordHasher = new();

    public string GenerateOtpCode()
    {
        return Random.Shared.Next(0, 1_000_000).ToString("D6");
    }

    public string HashOtpCode(EmailOtp otp, string code)
    {
        return _passwordHasher.HashPassword(otp, code);
    }

    public bool VerifyOtpCode(EmailOtp otp, string code)
    {
        return _passwordHasher.VerifyHashedPassword(otp, otp.CodeHash, code) != PasswordVerificationResult.Failed;
    }
}
