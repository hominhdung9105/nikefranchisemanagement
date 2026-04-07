using System.Text;
using Mail.Application.Common.Interfaces.Services;

namespace Mail.Infrastructure.Services;

public class EmailTemplateRenderer : IEmailTemplateRenderer
{
    public string RenderMessage(string greetingName, IEnumerable<string> paragraphs, string? primaryActionLabel = null, string? primaryActionUrl = null)
    {
        var safeGreetingName = string.IsNullOrWhiteSpace(greetingName)
            ? "Bạn"
            : System.Net.WebUtility.HtmlEncode(greetingName);

        var safeActionLabel = System.Net.WebUtility.HtmlEncode(primaryActionLabel ?? string.Empty);
        var safeActionUrl = System.Net.WebUtility.HtmlEncode(primaryActionUrl ?? string.Empty);

        var builder = new StringBuilder();
        builder.AppendLine("<!DOCTYPE html>");
        builder.AppendLine("<html>");
        builder.AppendLine("<head>");
        builder.AppendLine("<meta charset=\"UTF-8\" />");
        builder.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />");
        builder.AppendLine("<title>Nike Franchise System</title>");
        builder.AppendLine("</head>");
        builder.AppendLine("<body style=\"margin:0;padding:0;background:#f3f4f6;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#111827;\">");
        builder.AppendLine("<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"background:#f3f4f6;padding:24px 12px;\">");
        builder.AppendLine("<tr>");
        builder.AppendLine("<td align=\"center\">");
        builder.AppendLine("<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"max-width:640px;background:#ffffff;border:1px solid #e5e7eb;border-radius:14px;overflow:hidden;\">");
        builder.AppendLine("<tr><td style=\"background:#111827;padding:18px 24px;color:#ffffff;font-size:18px;font-weight:700;letter-spacing:.2px;\">Nike Franchise System</td></tr>");
        builder.AppendLine("<tr><td style=\"padding:24px;\">");
        builder.Append("<p style=\"margin:0 0 14px;font-size:15px;line-height:1.7;\">Chào ")
            .Append(safeGreetingName)
            .AppendLine(",</p>");

        foreach (var paragraph in paragraphs.Where(p => !string.IsNullOrWhiteSpace(p)))
        {
            builder.Append("<p style=\"margin:0 0 14px;font-size:15px;line-height:1.7;color:#1f2937;\">")
                .Append(paragraph)
                .AppendLine("</p>");
        }

        if (!string.IsNullOrWhiteSpace(primaryActionLabel) && !string.IsNullOrWhiteSpace(primaryActionUrl))
        {
            builder.AppendLine("<div style=\"margin:24px 0 18px;\">");
            builder.Append("<a href=\"")
                .Append(safeActionUrl)
                .Append("\" style=\"display:inline-block;background:#111827;color:#ffffff;padding:12px 20px;border-radius:8px;text-decoration:none;font-size:14px;font-weight:600;\">")
                .Append(safeActionLabel)
                .AppendLine("</a>");
            builder.AppendLine("</div>");
            builder.Append("<p style=\"margin:0 0 14px;font-size:13px;line-height:1.6;color:#4b5563;\">Nếu nút không hoạt động, vui lòng sao chép liên kết sau vào trình duyệt: <a href=\"")
                .Append(safeActionUrl)
                .Append("\" style=\"color:#2563eb;text-decoration:underline;word-break:break-all;\">")
                .Append(safeActionUrl)
                .AppendLine("</a></p>");
        }

        builder.AppendLine("<p style=\"margin:18px 0 0;font-size:15px;line-height:1.7;\">Trân trọng,<br/><strong>Nike Franchise System</strong></p>");
        builder.AppendLine("</td></tr>");
        builder.AppendLine("<tr><td style=\"padding:14px 24px;background:#f9fafb;border-top:1px solid #e5e7eb;font-size:12px;line-height:1.6;color:#6b7280;\">Email này được gửi tự động từ hệ thống. Vui lòng không trả lời trực tiếp email này.</td></tr>");
        builder.AppendLine("</table>");
        builder.AppendLine("</td>");
        builder.AppendLine("</tr>");
        builder.AppendLine("</table>");
        builder.AppendLine("</body>");
        builder.AppendLine("</html>");

        return builder.ToString();
    }
}

