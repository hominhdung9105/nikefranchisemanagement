using System.Net;
using System.Net.Mail;
using System.Text;
using Mail.Application.Common.Interfaces.Services;
using Mail.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Mail.Infrastructure.Services;

public class SmtpEmailSender : ISmtpEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailSettings> options, ILogger<SmtpEmailSender> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string bodyHtml, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) || string.IsNullOrWhiteSpace(_settings.FromEmail))
            throw new InvalidOperationException("Mail SMTP settings are not configured correctly.");

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.UseSsl,
            Credentials = string.IsNullOrWhiteSpace(_settings.SmtpUser)
                ? null
                : new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = bodyHtml,
            IsBodyHtml = true,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        message.To.Add(toEmail);

        _logger.LogInformation(
            "Sending email to {ToEmail} via {Host}:{Port} (UseSsl={UseSsl})",
            toEmail,
            _settings.SmtpHost,
            _settings.SmtpPort,
            _settings.UseSsl);

        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);

        _logger.LogInformation("Email sent successfully to {ToEmail} with subject {Subject}", toEmail, subject);
    }
}
