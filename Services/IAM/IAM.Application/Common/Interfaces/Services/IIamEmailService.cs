namespace IAM.Application.Common.Interfaces.Services;

public interface IIamEmailService
{
    Task PublishStaffWelcomeEmailAsync(string toEmail, string fullName, string username, string temporaryPassword, string role);
    Task PublishFranchiseeWelcomeEmailAsync(Guid franchiseeId, string toEmail, string fullName, string temporaryPassword);
    Task PublishEmailVerificationOtpAsync(string toEmail, string fullName, string otpCode, int expiresInMinutes);
    Task PublishPasswordResetOtpAsync(string toEmail, string fullName, string otpCode, int expiresInMinutes);
}
