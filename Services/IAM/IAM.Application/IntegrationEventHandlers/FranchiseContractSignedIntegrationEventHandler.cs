using IAM.Application.Dtos.AuthDtos;
using IAM.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

public class FranchiseContractSignedIntegrationEventHandler : IIntegrationEventHandler<FranchiseContractSignedIntegrationEvent>
{
    private readonly IAuthService _authService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<FranchiseContractSignedIntegrationEventHandler> _logger;

    public FranchiseContractSignedIntegrationEventHandler(
        IAuthService authService,
        IEventBus eventBus,
        ILogger<FranchiseContractSignedIntegrationEventHandler> logger)
    {
        _authService = authService;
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
                Email = @event.FranchiseeEmail,
                Password = password,
                Role = "Franchisee"
            };

            // Register the user
            var tokenResponse = await _authService.RegisterAsync(registerDto);

            // Publish success event back to Franchise
            var successEvent = new FranchiseeUserCreatedIntegrationEvent
            {
                FranchiseeId = @event.FranchiseeId,
                FullName = @event.FranchiseeName,
                Email = @event.FranchiseeEmail,
                TemporaryPassword = password
            };

            _eventBus.PublishAsync(successEvent);//TODO: add async
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user for FranchiseContractSignedIntegrationEvent (ContractId: {ContractId})", @event.ContractId);
        }
    }

    private string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
