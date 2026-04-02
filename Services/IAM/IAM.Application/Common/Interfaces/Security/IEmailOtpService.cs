using IAM.Domain.Entities;

namespace IAM.Application.Common.Interfaces.Security;

public interface IEmailOtpService
{
    string GenerateOtpCode();
    string HashOtpCode(EmailOtp otp, string code);
    bool VerifyOtpCode(EmailOtp otp, string code);
}
