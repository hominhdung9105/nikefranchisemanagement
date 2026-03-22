namespace IAM.Application.Common.Interfaces.Services;

/// <summary>
/// Interface gửi email từ IAM service (welcome email, reset password, v.v.)
/// </summary>
public interface IIamEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string fullName, string username, string temporaryPassword);
}
