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
            "Chung toi da nhan duoc ho so dang ky franchise cua ban.",
            $"Ma ho so: <strong>{@event.ApplicationCode}</strong>",
            $"Trang thai hien tai: <strong>{@event.ApplicationStatus}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Franchise] Xac nhan nop ho so", body);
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
            $"Ho so <strong>{@event.ApplicationCode}</strong> cua ban da duoc duyet.",
            "Co van nhuong quyen se lien he voi ban som."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Thong bao tu he thong Nhuong quyen (Franchise)", body);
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
            $"Rat tiec, ho so <strong>{@event.ApplicationCode}</strong> cua ban tam thoi chua phu hop.",
            $"Ly do: <strong>{@event.RejectReason}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Thong bao tu he thong Nhuong quyen (Franchise)", body);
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
            $"Ho so <strong>{@event.ApplicationCode}</strong> da duoc mot consultant tiep nhan.",
            "Chung toi se som lien he voi ban."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "[Franchise] Ho so dang duoc tu van", body);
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
            $"Dia diem khao sat cua ho so <strong>{@event.ApplicationCode}</strong> da duoc phe duyet thanh cong."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Ket qua khao sat mat bang dat chuan", body);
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
            $"Mat bang cua ho so <strong>{@event.ApplicationCode}</strong> chua dat chi tieu.",
            $"Ly do: <strong>{@event.ReviewNote}</strong>"
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Ket qua khao sat mat bang", body);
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
            "Chung toi vui mung thong bao rang hop dong nhuong quyen cua ban da duoc tao thanh cong.",
            $"Ma hop dong: <strong>{@event.ContractCode}</strong>",
            $"Ngay bat dau: <strong>{@event.StartDate:dd/MM/yyyy}</strong>",
            $"Ngay ket thuc: <strong>{@event.EndDate:dd/MM/yyyy}</strong>",
            $"Khu vuc: <strong>{@event.Region}</strong>",
            $"Ty le phi nhuong quyen: <strong>{@event.RoyaltyRate}%</strong>",
            "Vui long nhan vao nut ben duoi de xem va ky hop dong."
        ],
        "Xem va Ky Hop Dong",
        @event.ContractSigningLink);
        await _sender.SendAsync(@event.RecipientEmail, $"Hop dong nhuong quyen #{@event.ContractCode} da san sang", body);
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
            $"Hop dong <strong>{@event.ContractCode}</strong> da san sang de ban ky.",
            "Vui long dang nhap he thong de xem va ky hop dong."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Hop dong nhuong quyen da duoc chuan bi san sang", body);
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
            "Chuc mung ban da chinh thuc tro thanh doi tac cua he thong Nike.",
            $"Email truy cap: <strong>{@event.RecipientEmail}</strong>",
            $"Mat khau tam thoi: <strong>{@event.TemporaryPassword}</strong>",
            "Vui long dang nhap tren he thong va doi mat khau ngay lap tuc."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Tai khoan dang nhap he thong Quan ly Nhuong quyen", body);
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
            $"Tai khoan <strong>{@event.Role}</strong> cua ban da duoc tao thanh cong trong he thong Nike Franchise Management.",
            $"Username: <strong>{@event.Username}</strong>",
            $"Email: <strong>{@event.RecipientEmail}</strong>",
            $"Mat khau tam thoi: <strong>{@event.TemporaryPassword}</strong>",
            "Vui long doi mat khau ngay khi dang nhap lan dau."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Welcome to Nike Franchise Management System", body);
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
            "Ban vua yeu cau xac thuc email cho tai khoan Nike Franchise Management.",
            $"Ma OTP cua ban la: <strong style=\"font-size:24px;letter-spacing:4px;\">{@event.OtpCode}</strong>",
            $"Ma nay co hieu luc trong <strong>{@event.ExpiresInMinutes} phut</strong>."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Ma OTP xac thuc email", body);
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
            "Ban vua yeu cau dat lai mat khau cho tai khoan Nike Franchise Management.",
            $"Ma OTP cua ban la: <strong style=\"font-size:24px;letter-spacing:4px;\">{@event.OtpCode}</strong>",
            $"Ma nay co hieu luc trong <strong>{@event.ExpiresInMinutes} phut</strong>.",
            "Neu ban khong thuc hien yeu cau nay, vui long bo qua email."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, "Ma OTP dat lai mat khau", body);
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
            $"Ban dang xac thuc de ky hop dong <strong>{@event.ContractCode}</strong>.",
            $"Ma OTP cua ban la: <strong style=\"font-size:24px;letter-spacing:4px;\">{@event.OtpCode}</strong>",
            $"Ma nay co hieu luc trong <strong>{@event.ExpiresInMinutes} phut</strong>."
        ]);
        await _sender.SendAsync(@event.RecipientEmail, $"OTP ky hop dong {@event.ContractCode}", body);
    }
}
