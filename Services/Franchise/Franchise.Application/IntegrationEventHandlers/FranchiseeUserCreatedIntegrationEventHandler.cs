using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace Franchise.Application.IntegrationEventHandlers;

public class FranchiseeUserCreatedIntegrationEventHandler : IIntegrationEventHandler<FranchiseeUserCreatedIntegrationEvent>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IEmailService _emailService;
    private readonly ILogger<FranchiseeUserCreatedIntegrationEventHandler> _logger;

    public FranchiseeUserCreatedIntegrationEventHandler(
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService,
        ILogger<FranchiseeUserCreatedIntegrationEventHandler> logger)
    {
        _franchiseeRepo = franchiseeRepo;
        _emailService   = emailService;
        _logger         = logger;
    }

    public async Task Handle(FranchiseeUserCreatedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling FranchiseeUserCreatedIntegrationEvent for FranchiseeId: {FranchiseeId}, UserId: {UserId}",
                @event.FranchiseeId, @event.UserId);

            // 1. Cập nhật Franchisee.UserId trong Franchise DB
            var updated = await _franchiseeRepo.UpdateUserIdAsync(@event.FranchiseeId, @event.UserId);
            if (updated)
            {
                _logger.LogInformation(
                    "Franchisee.UserId updated. FranchiseeId={FranchiseeId}, UserId={UserId}",
                    @event.FranchiseeId, @event.UserId);
            }
            else
            {
                _logger.LogWarning(
                    "Franchisee not found when updating UserId. FranchiseeId={FranchiseeId}",
                    @event.FranchiseeId);
            }

            // 2. Gửi email thông báo tài khoản
            var subject = "Tài khoản đăng nhập hệ thống Quản lý Nhượng quyền";
            var body = $@"<p>Chúc mừng {@event.FullName} đã chính thức trở thành Đối tác của hệ thống Nike!</p>
                         <p>Tài khoản để bạn truy cập vào Portal Franchisee:</p>
                         <ul>
                            <li>Email truy cập: <strong>{@event.Email}</strong></li>
                            <li>Mật khẩu tạm thời: <strong>{@event.TemporaryPassword}</strong></li>
                         </ul>
                         <p>Vui lòng đăng nhập trên hệ thống và thao tác đổi mật khẩu ngay lập tức.</p>";

            await _emailService.SendAsync(@event.Email, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling FranchiseeUserCreatedIntegrationEvent for FranchiseeId: {FranchiseeId}",
                @event.FranchiseeId);
        }
    }
}
