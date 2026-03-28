using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.CreateStaff;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

/// <summary>
/// Receives staff/manager account creation requests from Franchise service,
/// creates User + StaffProfile in IAM, then sends the welcome email.
/// </summary>
public class StaffAccountCreationRequestedIntegrationEventHandler
    : IIntegrationEventHandler<StaffAccountCreationRequestedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly IIamEmailService _emailService;
    private readonly ILogger<StaffAccountCreationRequestedIntegrationEventHandler> _logger;

    public StaffAccountCreationRequestedIntegrationEventHandler(
        IMediator mediator,
        IIamEmailService emailService,
        ILogger<StaffAccountCreationRequestedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(StaffAccountCreationRequestedIntegrationEvent @event)
    {
        _logger.LogInformation(
            "Handling StaffAccountCreationRequested. FranchiseeId={FranchiseeId}, Email={Email}, Role={Role}, StoreId={StoreId}",
            @event.FranchiseeId,
            @event.Email,
            @event.Role,
            @event.StoreId);

        try
        {
            var username = GenerateUsername(@event.Email);
            var password = GenerateTemporaryPassword();

            var dto = new CreateStaffRequestDto
            {
                Username = username,
                FullName = @event.FullName,
                Email = @event.Email,
                Password = password,
                StoreId = @event.StoreId,
                FranchiseeId = @event.FranchiseeId,
                Position = @event.Role,
                Role = @event.Role
            };

            var response = await _mediator.Send(new CreateStaffCommand(dto));

            if (response?.Succeeded != true)
            {
                _logger.LogWarning(
                    "Failed to create staff account for Email={Email}, Role={Role}, StoreId={StoreId}. Message={Message}",
                    @event.Email,
                    @event.Role,
                    @event.StoreId,
                    response?.Message);
                return;
            }

            _logger.LogInformation(
                "Staff account created successfully. UserId={UserId}, Email={Email}, Role={Role}, StoreId={StoreId}",
                response.Data?.Id,
                @event.Email,
                @event.Role,
                @event.StoreId);

            await _emailService.SendWelcomeEmailAsync(
                toEmail: @event.Email,
                fullName: @event.FullName,
                username: username,
                temporaryPassword: password);

            _logger.LogInformation(
                "Welcome email dispatch attempted for Email={Email}, Role={Role}",
                @event.Email,
                @event.Role);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling StaffAccountCreationRequestedIntegrationEvent for Email={Email}, Role={Role}, StoreId={StoreId}",
                @event.Email,
                @event.Role,
                @event.StoreId);
        }
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        return new string(
            Enumerable.Repeat(chars, 12)
                .Select(s => s[Random.Shared.Next(s.Length)])
                .ToArray());
    }

    private static string GenerateUsername(string email)
    {
        var baseUsername = email.Split('@')[0].Trim();
        if (string.IsNullOrWhiteSpace(baseUsername))
            baseUsername = "staff";

        return $"{baseUsername}{Random.Shared.Next(1000, 9999)}";
    }
}
