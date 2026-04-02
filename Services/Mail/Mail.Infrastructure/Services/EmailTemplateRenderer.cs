using System.Text;
using Mail.Application.Common.Interfaces.Services;

namespace Mail.Infrastructure.Services;

public class EmailTemplateRenderer : IEmailTemplateRenderer
{
    public string RenderMessage(string greetingName, IEnumerable<string> paragraphs, string? primaryActionLabel = null, string? primaryActionUrl = null)
    {
        var builder = new StringBuilder();
        builder.AppendLine("<!DOCTYPE html>");
        builder.AppendLine("<html><head><meta charset=\"UTF-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head>");
        builder.AppendLine("<body style=\"font-family: Arial, sans-serif; color: #222; line-height: 1.6;\">");
        builder.Append("<p>Chao ").Append(System.Net.WebUtility.HtmlEncode(greetingName)).AppendLine(",</p>");

        foreach (var paragraph in paragraphs.Where(p => !string.IsNullOrWhiteSpace(p)))
        {
            builder.Append("<p>").Append(paragraph).AppendLine("</p>");
        }

        if (!string.IsNullOrWhiteSpace(primaryActionLabel) && !string.IsNullOrWhiteSpace(primaryActionUrl))
        {
            builder.AppendLine("<div style=\"margin: 24px 0;\">");
            builder.Append("<a href=\"")
                .Append(System.Net.WebUtility.HtmlEncode(primaryActionUrl))
                .Append("\" style=\"display:inline-block;background-color:#111827;color:#ffffff;padding:12px 20px;text-decoration:none;border-radius:6px;\">")
                .Append(System.Net.WebUtility.HtmlEncode(primaryActionLabel))
                .AppendLine("</a>");
            builder.AppendLine("</div>");
            builder.Append("<p>Neu nut tren khong mo duoc, hay sao chep link nay vao trinh duyet: <a href=\"")
                .Append(System.Net.WebUtility.HtmlEncode(primaryActionUrl))
                .Append("\">")
                .Append(System.Net.WebUtility.HtmlEncode(primaryActionUrl))
                .AppendLine("</a></p>");
        }

        builder.AppendLine("<p>Tran trong,<br/>Nike Franchise System</p>");
        builder.AppendLine("</body></html>");
        return builder.ToString();
    }
}
