using Mail.Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Mail;

namespace Mail.Application.IntegrationEventHandlers;

internal static class MailEventLog
{
    public static void LogStart(ILogger logger, string eventName, string recipientEmail, Guid eventId)
        => logger.LogInformation("Handling {EventName} for {RecipientEmail}, EventId={EventId}", eventName, recipientEmail, eventId);
}

public class ApplicationSubmittedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ApplicationSubmittedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ApplicationSubmittedEmailRequestedIntegrationEventHandler> _logger;

    public ApplicationSubmittedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ApplicationSubmittedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ApplicationSubmittedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ApplicationSubmittedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            "Chúng tôi đã nhận được hồ sơ đăng ký nhượng quyền của bạn.",
            $"Mã hồ sơ: <strong>{@event.ApplicationCode}</strong>",
            $"Trạng thái hiện tại: <strong>{@event.ApplicationStatus}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Xác nhận nộp hồ sơ", body);
    }
}

public class ApplicationApprovedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ApplicationApprovedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ApplicationApprovedEmailRequestedIntegrationEventHandler> _logger;

    public ApplicationApprovedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ApplicationApprovedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ApplicationApprovedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ApplicationApprovedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Hồ sơ <strong>{@event.ApplicationCode}</strong> của bạn đã được duyệt.",
            "Cố vấn chuyên môn sẽ liên hệ với bạn trong thời gian sớm nhất."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Thông báo phê duyệt hồ sơ", body);
    }
}

public class ApplicationRejectedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ApplicationRejectedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ApplicationRejectedEmailRequestedIntegrationEventHandler> _logger;

    public ApplicationRejectedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ApplicationRejectedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ApplicationRejectedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ApplicationRejectedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Rất tiếc, hồ sơ <strong>{@event.ApplicationCode}</strong> của bạn tạm thời chưa phù hợp.",
            $"Lý do: <strong>{@event.RejectReason}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Thông báo từ chối hồ sơ", body);
    }
}

public class ConsultantAssignedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ConsultantAssignedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ConsultantAssignedEmailRequestedIntegrationEventHandler> _logger;

    public ConsultantAssignedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ConsultantAssignedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ConsultantAssignedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ConsultantAssignedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Hồ sơ <strong>{@event.ApplicationCode}</strong> đã được một chuyên viên tư vấn tiếp nhận.",
            "Chúng tôi sẽ sớm liên hệ với bạn để tiếp tục quy trình."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Chỉ định tư vấn viên hồ sơ", body);
    }
}

public class SiteInspectionApprovedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<SiteInspectionApprovedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<SiteInspectionApprovedEmailRequestedIntegrationEventHandler> _logger;

    public SiteInspectionApprovedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<SiteInspectionApprovedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(SiteInspectionApprovedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(SiteInspectionApprovedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Địa điểm khảo sát của hồ sơ <strong>{@event.ApplicationCode}</strong> đã được phê duyệt thành công."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Kết quả khảo sát mặt bằng đạt chuẩn", body);
    }
}

public class SiteInspectionRejectedEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<SiteInspectionRejectedEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<SiteInspectionRejectedEmailRequestedIntegrationEventHandler> _logger;

    public SiteInspectionRejectedEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<SiteInspectionRejectedEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(SiteInspectionRejectedEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(SiteInspectionRejectedEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Mặt bằng của hồ sơ <strong>{@event.ApplicationCode}</strong> chưa đạt chỉ tiêu.",
            $"Lý do: <strong>{@event.ReviewNote}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Kết quả khảo sát mặt bằng không đạt", body);
    }
}

public class ContractNotificationEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ContractNotificationEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ContractNotificationEmailRequestedIntegrationEventHandler> _logger;

    public ContractNotificationEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ContractNotificationEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ContractNotificationEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ContractNotificationEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            "Chúng tôi vui mừng thông báo rằng hợp đồng nhượng quyền của bạn đã được tạo thành công.",
            $"Mã hợp đồng: <strong>{@event.ContractCode}</strong>",
            $"Ngày bắt đầu: <strong>{@event.StartDate:dd/MM/yyyy}</strong>",
            $"Ngày kết thúc: <strong>{@event.EndDate:dd/MM/yyyy}</strong>",
            $"Khu vực: <strong>{@event.Region}</strong>",
            $"Tỷ lệ phí nhượng quyền: <strong>{@event.RoyaltyRate}%</strong>",
            "Vui lòng nhấn vào nút bên dưới để xem và ký hợp đồng."
        ],
        "Xem và Ký Hợp Đồng",
        @event.ContractSigningLink);
        await _sender.SendAsync(@event.RecipientEmail, $"[Nike Franchise] Hợp đồng nhượng quyền #{@event.ContractCode} đã sẵn sàng", body);
    }
}

public class ContractSentEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<ContractSentEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ContractSentEmailRequestedIntegrationEventHandler> _logger;

    public ContractSentEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<ContractSentEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ContractSentEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ContractSentEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Hợp đồng <strong>{@event.ContractCode}</strong> đã sẵn sàng để bạn ký.",
            "Vui lòng đăng nhập hệ thống để xem và ký hợp đồng."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Hợp đồng nhượng quyền đã được chuẩn bị sẵn sàng", body);
    }
}

public class FranchiseeWelcomeEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<FranchiseeWelcomeEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<FranchiseeWelcomeEmailRequestedIntegrationEventHandler> _logger;

    public FranchiseeWelcomeEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<FranchiseeWelcomeEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(FranchiseeWelcomeEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(FranchiseeWelcomeEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            "Chúc mừng bạn đã chính thức trở thành đối tác của hệ thống Nike.",
            $"Email truy cập: <strong>{@event.RecipientEmail}</strong>",
            $"Mật khẩu tạm thời: <strong>{@event.TemporaryPassword}</strong>",
            "Vui lòng đăng nhập vào hệ thống và đổi mật khẩu ngay lập tức."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Tài khoản đăng nhập hệ thống", body);
    }
}

public class StaffWelcomeEmailRequestedIntegrationEventHandler : IIntegrationEventHandler<StaffWelcomeEmailRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<StaffWelcomeEmailRequestedIntegrationEventHandler> _logger;

    public StaffWelcomeEmailRequestedIntegrationEventHandler(ISmtpEmailSender sender, IEmailTemplateRenderer renderer, ILogger<StaffWelcomeEmailRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(StaffWelcomeEmailRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(StaffWelcomeEmailRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Tài khoản <strong>{@event.Role}</strong> của bạn đã được tạo thành công trong hệ thống Nike Franchise Management.",
            $"Tên đăng nhập: <strong>{@event.Username}</strong>",
            $"Email: <strong>{@event.RecipientEmail}</strong>",
            $"Mật khẩu tạm thời: <strong>{@event.TemporaryPassword}</strong>",
            "Vui lòng đổi mật khẩu ngay khi đăng nhập lần đầu."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Chào mừng bạn đến với hệ thống", body);
    }
}

public class EmailVerificationOtpRequestedIntegrationEventHandler : IIntegrationEventHandler<EmailVerificationOtpRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<EmailVerificationOtpRequestedIntegrationEventHandler> _logger;

    public EmailVerificationOtpRequestedIntegrationEventHandler(
        ISmtpEmailSender sender,
        IEmailTemplateRenderer renderer,
        ILogger<EmailVerificationOtpRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(EmailVerificationOtpRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(EmailVerificationOtpRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            "Bạn vừa yêu cầu xác thực email cho tài khoản Nike Franchise Management.",
            $"Mã OTP của bạn là: <strong style=\"font-size:32px;letter-spacing:6px;color:#111111;display:block;margin:10px 0;\">{@event.OtpCode}</strong>",
            $"Mã này có hiệu lực trong vòng <strong>{@event.ExpiresInMinutes} phút</strong>."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Mã OTP xác thực email", body);
    }
}

public class PasswordResetOtpRequestedIntegrationEventHandler : IIntegrationEventHandler<PasswordResetOtpRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<PasswordResetOtpRequestedIntegrationEventHandler> _logger;

    public PasswordResetOtpRequestedIntegrationEventHandler(
        ISmtpEmailSender sender,
        IEmailTemplateRenderer renderer,
        ILogger<PasswordResetOtpRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(PasswordResetOtpRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(PasswordResetOtpRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            "Bạn vừa yêu cầu đặt lại mật khẩu cho tài khoản Nike Franchise Management.",
            $"Mã OTP của bạn là: <strong style=\"font-size:32px;letter-spacing:6px;color:#111111;display:block;margin:10px 0;\">{@event.OtpCode}</strong>",
            $"Mã này có hiệu lực trong vòng <strong>{@event.ExpiresInMinutes} phút</strong>.",
            "Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Nike Franchise] Mã OTP đặt lại mật khẩu", body);
    }
}

public class ContractSigningOtpRequestedIntegrationEventHandler : IIntegrationEventHandler<ContractSigningOtpRequestedIntegrationEvent>
{
    private readonly ISmtpEmailSender _sender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly ILogger<ContractSigningOtpRequestedIntegrationEventHandler> _logger;

    public ContractSigningOtpRequestedIntegrationEventHandler(
        ISmtpEmailSender sender,
        IEmailTemplateRenderer renderer,
        ILogger<ContractSigningOtpRequestedIntegrationEventHandler> logger)
    {
        _sender = sender;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task Handle(ContractSigningOtpRequestedIntegrationEvent @event)
    {
        MailEventLog.LogStart(_logger, nameof(ContractSigningOtpRequestedIntegrationEvent), @event.RecipientEmail, @event.EventId);
        var body = _renderer.RenderMessage(@event.RecipientName,
        [
            $"Bạn đang xác thực để ký bản hợp đồng <strong>{@event.ContractCode}</strong>.",
            $"Mã OTP của bạn là: <strong style=\"font-size:32px;letter-spacing:6px;color:#111111;display:block;margin:10px 0;\">{@event.OtpCode}</strong>",
            $"Mã này có hiệu lực trong vòng <strong>{@event.ExpiresInMinutes} phút</strong>."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, $"[Nike Franchise] OTP xác thực ký hợp đồng {@event.ContractCode}", body);
    }
}
