using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Franchise.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly IContractAccessTokenService _contractAccessTokenService;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailSettings> options,
        IContractAccessTokenService contractAccessTokenService,
        ILogger<EmailService> logger)
    {
        _settings = options.Value;
        _contractAccessTokenService = contractAccessTokenService;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) ||
            string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            _logger.LogError(
                "Email settings are invalid. SmtpHost configured: {HasSmtpHost}, FromEmail configured: {HasFromEmail}",
                !string.IsNullOrWhiteSpace(_settings.SmtpHost),
                !string.IsNullOrWhiteSpace(_settings.FromEmail));
            throw new InvalidOperationException("EmailSettings is not configured correctly.");
        }

        try
        {
            _logger.LogInformation(
                "Sending email to {ToEmail} via {SmtpHost}:{SmtpPort} (UseSsl={UseSsl}, HasUsername={HasUsername}) with subject {Subject}",
                toEmail,
                _settings.SmtpHost,
                _settings.SmtpPort,
                _settings.UseSsl,
                !string.IsNullOrWhiteSpace(_settings.SmtpUser),
                subject);

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.UseSsl,
                Credentials = string.IsNullOrWhiteSpace(_settings.SmtpUser)
                    ? null
                    : new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword)
            };

            var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };

            message.To.Add(toEmail);

            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Email sent successfully to {ToEmail} with subject {Subject}",
                toEmail,
                subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send email to {ToEmail} via {SmtpHost}:{SmtpPort} (UseSsl={UseSsl}, HasUsername={HasUsername})",
                toEmail,
                _settings.SmtpHost,
                _settings.SmtpPort,
                _settings.UseSsl,
                !string.IsNullOrWhiteSpace(_settings.SmtpUser));
            throw;
        }
    }

    public async Task SendContractNotificationAsync(
        string toEmail,
        string franchiseeName,
        string contractCode,
        decimal royaltyRate,
        DateTime startDate,
        DateTime endDate,
        string region,
        Guid contractId)
    {
        if (string.IsNullOrWhiteSpace(_settings.FrontendUrl))
        {
            throw new InvalidOperationException("FrontendUrl is not configured in EmailSettings.");
        }

        var token = Uri.EscapeDataString(_contractAccessTokenService.GenerateContractAccessToken(contractId));
        var contractSigningLink =
            $"{_settings.FrontendUrl.TrimEnd('/')}{_settings.ContractSigningPath}?contractId={contractId}&token={token}";

        var subject = $"Hợp đồng nhượng quyền #{contractCode} đã sẵn sàng";

        var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset=""UTF-8"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                </head>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Chào {franchiseeName},</h2>
                    <p>Chúng tôi vui mừng thông báo rằng hợp đồng nhượng quyền của bạn đã được tạo thành công!</p>

                    <div style='background-color: #f5f5f5; padding: 15px; margin: 20px 0; border-radius: 5px;'>
                        <strong>Thông tin hợp đồng:</strong><br/>
                        Mã hợp đồng: <strong>{contractCode}</strong><br/>
                        Ngày bắt đầu: <strong>{startDate:dd/MM/yyyy}</strong><br/>
                        Ngày kết thúc: <strong>{endDate:dd/MM/yyyy}</strong><br/>
                        Khu vực: <strong>{region}</strong><br/>
                        Tỷ lệ phí nhượng quyền: <strong>{royaltyRate}%</strong>
                    </div>

                    <p>Vui lòng nhấn vào nút bên dưới để xem và ký hợp đồng:</p>

                    <a href='{contractSigningLink}' 
                       style='display: inline-block; background-color: #007bff; color: white; padding: 12px 24px; 
                              text-decoration: none; border-radius: 5px; margin: 10px 0;'>
                        Xem và Ký Hợp Đồng
                    </a>

                    <p style='margin-top: 20px;'>
                        Hoặc copy link sau vào trình duyệt:<br/>
                        <a href='{contractSigningLink}'>{contractSigningLink}</a>
                    </p>

                    <p style='margin-top: 30px; color: #666;'>
                        Nếu bạn có bất kỳ câu hỏi nào, vui lòng liên hệ với chúng tôi.<br/>
                        Trân trọng,<br/>
                        Đội ngũ Nike Franchise Management
                    </p>
                </body>
                </html>";

        await SendAsync(toEmail, subject, body);
    }
}
