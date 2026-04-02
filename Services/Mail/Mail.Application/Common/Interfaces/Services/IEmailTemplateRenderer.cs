namespace Mail.Application.Common.Interfaces.Services;

public interface IEmailTemplateRenderer
{
    string RenderMessage(string greetingName, IEnumerable<string> paragraphs, string? primaryActionLabel = null, string? primaryActionUrl = null);
}
