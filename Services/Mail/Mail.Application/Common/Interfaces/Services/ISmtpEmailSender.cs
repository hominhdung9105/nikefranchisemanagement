namespace Mail.Application.Common.Interfaces.Services;

public interface ISmtpEmailSender
{
    Task SendAsync(string toEmail, string subject, string bodyHtml, CancellationToken cancellationToken = default);
}
