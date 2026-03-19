using IAM.Application.Dtos.AuthDtos;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

public class FranchiseContractSignedIntegrationEventHandler : IIntegrationEventHandler<FranchiseContractSignedIntegrationEvent>
{
    private readonly IAuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;
    private readonly ILogger<FranchiseContractSignedIntegrationEventHandler> _logger;

    public FranchiseContractSignedIntegrationEventHandler(
        IAuthService authService,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        ILogger<FranchiseContractSignedIntegrationEventHandler> logger)
    {
        _authService = authService;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task Handle(FranchiseContractSignedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation("Handling FranchiseContractSignedIntegrationEvent for ContractId: {ContractId}", @event.ContractId);

            string username = @event.FranchiseeEmail.Split('@')[0];
            string password = GenerateTemporaryPassword();

            var registerDto = new RegisterRequestDto
            {
                Username = username,
                Email    = @event.FranchiseeEmail,
                Password = password,
                Role     = "Franchisee"
            };

            // 1. Register user (đồng thời tạo UserRole = Franchisee bên trong RegisterAsync)
            var tokenResponse = await _authService.RegisterAsync(registerDto);
            var userId = Guid.Parse(tokenResponse.User.Id);

            // 2. Tạo FranchiseeProfile liên kết UserId ↔ FranchiseeId trong IAM DB
            var profile = new FranchiseeProfile
            {
                UserId       = userId,
                FranchiseeId = @event.FranchiseeId,
                FullName     = @event.FranchiseeName,
                PhoneNumber  = string.IsNullOrWhiteSpace(@event.PhoneNumber) ? null : @event.PhoneNumber,
                NationalId   = string.IsNullOrWhiteSpace(@event.NationalId) ? null : @event.NationalId,
                CreatedAt    = DateTime.UtcNow
            };
            await _unitOfWork.FranchiseeProfiles.AddAsync(profile);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "FranchiseeProfile created. UserId={UserId}, FranchiseeId={FranchiseeId}",
                userId, @event.FranchiseeId);

            // 3. Publish event về Franchise service để cập nhật Franchisee.UserId + gửi email
            var successEvent = new FranchiseeUserCreatedIntegrationEvent
            {
                UserId            = userId,
                FranchiseeId      = @event.FranchiseeId,
                FullName          = @event.FranchiseeName,
                Email             = @event.FranchiseeEmail,
                TemporaryPassword = password
            };

            await _eventBus.PublishAsync(successEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling FranchiseContractSignedIntegrationEvent (ContractId: {ContractId})", @event.ContractId);
        }
    }

    private string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
