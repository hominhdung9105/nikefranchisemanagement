using System.Net;
using System.Net.Mail;
using IAM.Application.Common.Interfaces.Services;
using IAM.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IAM.Infrastructure.Services;

public class IamEmailService : IIamEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<IamEmailService> _logger;

    public IamEmailService(IOptions<EmailSettings> settings, ILogger<IamEmailService> logger)
    {
        _settings = settings.Value;
        _logger   = logger;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string fullName, string username, string temporaryPassword)
    {
        try
        {
            var subject = "Welcome to Nike Franchise Management System";
            var body = $"""
                <html><body>
                <h2>Chào mừng {fullName}!</h2>
                <p>Tài khoản của bạn đã được tạo thành công trong hệ thống Nike Franchise Management.</p>
                <table border="1" cellpadding="8" cellspacing="0">
                    <tr><td><strong>Username</strong></td><td>{username}</td></tr>
                    <tr><td><strong>Email</strong></td><td>{toEmail}</td></tr>
                    <tr><td><strong>Mật khẩu tạm thời</strong></td><td><code>{temporaryPassword}</code></td></tr>
                </table>
                <p style="color:red;"><strong>Vui lòng đổi mật khẩu ngay khi đăng nhập lần đầu.</strong></p>
                <br/><p>Trân trọng,<br/>Nike Franchise Team</p>
                </body></html>
                """;

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl   = _settings.UseSsl,
                Credentials = string.IsNullOrEmpty(_settings.SmtpUser)
                    ? null
                    : new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword)
            };

            var message = new MailMessage
            {
                From       = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject    = subject,
                Body       = body,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            await client.SendMailAsync(message);
            _logger.LogInformation("Welcome email sent to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome email to {Email}", toEmail);
            // Không throw — email lỗi không ảnh hưởng flow tạo account
        }
    }
}
