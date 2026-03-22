using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.CreateStaff;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

/// <summary>
/// Nhận event từ Franchise service khi franchisee yêu cầu tạo staff/manager account.
/// Tạo User + StaffProfile (position = Staff/Manager) trong IAM DB.
/// </summary>
public class StaffAccountCreationRequestedIntegrationEventHandler
    : IIntegrationEventHandler<StaffAccountCreationRequestedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<StaffAccountCreationRequestedIntegrationEventHandler> _logger;

    public StaffAccountCreationRequestedIntegrationEventHandler(
        IMediator mediator,
        ILogger<StaffAccountCreationRequestedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _logger   = logger;
    }

    public async Task Handle(StaffAccountCreationRequestedIntegrationEvent @event)
    {
        _logger.LogInformation(
            "Handling StaffAccountCreationRequested — FranchiseeId={FranchiseeId}, Email={Email}, Role={Role}, StoreId={StoreId}",
            @event.FranchiseeId, @event.Email, @event.Role, @event.StoreId);

        try
        {
            var username = @event.Email.Split('@')[0];
            var password = GenerateTemporaryPassword();

            // IAM CreateStaffCommand tạo User + StaffProfile cùng 1 lần (atomic)
            var dto = new CreateStaffRequestDto
            {
                Username     = username,
                Email        = @event.Email,
                Password     = password,
                StoreId      = @event.StoreId,
                FranchiseeId = @event.FranchiseeId,
                // Position map từ Role: "Manager" → Manager, "Staff" → Staff
                Position     = @event.Role,
                Role         = @event.Role
            };

            var response = await _mediator.Send(new CreateStaffCommand(dto));

            if (response?.Succeeded == true)
            {
                _logger.LogInformation(
                    "Staff account + StaffProfile created. UserId={UserId}, Email={Email}, Role={Role}, StoreId={StoreId}",
                    response.Data?.Id, @event.Email, @event.Role, @event.StoreId);
            }
            else
            {
                _logger.LogWarning(
                    "Failed to create staff account for Email={Email}. Message={Message}",
                    @event.Email, response?.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling StaffAccountCreationRequestedIntegrationEvent for Email={Email}", @event.Email);
        }
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
