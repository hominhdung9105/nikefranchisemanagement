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
        builder.AppendLine("<body style=\"margin:0;padding:0;background-color:#f4f4f5;font-family:'Helvetica Neue',Helvetica,Arial,sans-serif;color:#333333;\">");
        builder.AppendLine("<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"background-color:#f4f4f5;padding:40px 20px;\">");
        builder.AppendLine("<tr>");
        builder.AppendLine("<td align=\"center\">");
        builder.AppendLine("<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"max-width:600px;background-color:#ffffff;border-radius:8px;overflow:hidden;box-shadow:0 4px 10px rgba(0,0,0,0.05);\">");
        
        // Header
        builder.AppendLine("<tr><td style=\"background-color:#111111;padding:30px 40px;text-align:center;\">");
        builder.AppendLine("<div style=\"color:#ffffff;font-size:24px;font-weight:700;margin:0;letter-spacing:2px;text-transform:uppercase;\">Nike Franchise</div>");
        builder.AppendLine("</td></tr>");
        
        // Body Content
        builder.AppendLine("<tr><td style=\"padding:40px;\">");
        builder.Append("<p style=\"margin:0 0 20px;font-size:16px;line-height:1.6;color:#333333;\">Chào <strong>")
            .Append(safeGreetingName)
            .AppendLine("</strong>,</p>");

        foreach (var paragraph in paragraphs.Where(p => !string.IsNullOrWhiteSpace(p)))
        {
            builder.Append("<p style=\"margin:0 0 20px;font-size:16px;line-height:1.6;color:#4a4a4a;\">")
                .Append(paragraph)
                .AppendLine("</p>");
        }

        if (!string.IsNullOrWhiteSpace(primaryActionLabel) && !string.IsNullOrWhiteSpace(primaryActionUrl))
        {
            builder.AppendLine("<div style=\"margin:30px 0;text-align:center;\">");
            builder.Append("<a href=\"")
                .Append(safeActionUrl)
                .Append("\" style=\"display:inline-block;background-color:#111111;color:#ffffff;padding:14px 30px;border-radius:4px;text-decoration:none;font-size:16px;font-weight:bold;letter-spacing:1px;text-transform:uppercase;\">")
                .Append(safeActionLabel)
                .AppendLine("</a>");
            builder.AppendLine("</div>");
            builder.Append("<p style=\"margin:0 0 20px;font-size:13px;line-height:1.5;color:#888888;text-align:center;\">Nếu nút không hoạt động, vui lòng sao chép liên kết sau vào trình duyệt:<br/><a href=\"")
                .Append(safeActionUrl)
                .Append("\" style=\"color:#111111;text-decoration:underline;word-break:break-all;\">")
                .Append(safeActionUrl)
                .AppendLine("</a></p>");
        }

        builder.AppendLine("<p style=\"margin:30px 0 0;font-size:16px;line-height:1.6;color:#333333;\">Trân trọng,<br/><strong>Nike Franchise System</strong></p>");
        builder.AppendLine("</td></tr>");
        
        // Footer
        builder.AppendLine("<tr><td style=\"padding:20px 40px;background-color:#fafafa;border-top:1px solid #eeeeee;text-align:center;\">");
        builder.AppendLine("<p style=\"margin:0;font-size:12px;line-height:1.5;color:#888888;\">Email này được gửi tự động từ hệ thống.<br/>Vui lòng không trả lời trực tiếp email này.</p>");
        builder.AppendLine("</td></tr>");

        builder.AppendLine("</table>");
        builder.AppendLine("</td>");
        builder.AppendLine("</tr>");
        builder.AppendLine("</table>");
        builder.AppendLine("</body>");
        builder.AppendLine("</html>");

        return builder.ToString();
    }
}
