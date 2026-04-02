using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.CreateStaff;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

public class StaffAccountCreationRequestedIntegrationEventHandler : IIntegrationEventHandler<StaffAccountCreationRequestedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<StaffAccountCreationRequestedIntegrationEventHandler> _logger;

    public StaffAccountCreationRequestedIntegrationEventHandler(
        IMediator mediator,
        ILogger<StaffAccountCreationRequestedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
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

        var dto = new CreateStaffRequestDto
        {
            FullName = @event.FullName,
            Email = @event.Email,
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
    }
}
