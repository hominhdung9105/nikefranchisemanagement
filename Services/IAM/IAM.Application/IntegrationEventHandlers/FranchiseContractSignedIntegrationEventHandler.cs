using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Auth.Commands.Register;
using IAM.Application.Features.Common.Dtos.AuthDtos;
using IAM.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.IAM;

namespace IAM.Application.IntegrationEventHandlers;

public class FranchiseContractSignedIntegrationEventHandler : IIntegrationEventHandler<FranchiseContractSignedIntegrationEvent>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly IEventBus _eventBus;
    private readonly IIamEmailService _emailService;
    private readonly ILogger<FranchiseContractSignedIntegrationEventHandler> _logger;

    public FranchiseContractSignedIntegrationEventHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IProfileServiceClient profileServiceClient,
        IEventBus eventBus,
        IIamEmailService emailService,
        ILogger<FranchiseContractSignedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _profileServiceClient = profileServiceClient;
        _eventBus = eventBus;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(FranchiseContractSignedIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling FranchiseContractSignedIntegrationEvent for ContractId: {ContractId}",
                @event.ContractId);

            var existingUser = await _unitOfWork.Auth.GetUserBasicByEmailAsync(@event.FranchiseeEmail);
            Guid userId;
            var temporaryPassword = string.Empty;

            if (existingUser == null)
            {
                var username = await GenerateUniqueUsernameAsync(@event.FranchiseeEmail);
                temporaryPassword = GenerateTemporaryPassword();

                var registerDto = new RegisterRequestDto
                {
                    Username = username,
                    Email = @event.FranchiseeEmail,
                    Password = temporaryPassword,
                    Role = "Franchisee"
                };

                var registerResponse = await _mediator.Send(new RegisterCommand(registerDto));
                var userIdRaw = registerResponse.Data?.User?.Id;
                if (!Guid.TryParse(userIdRaw, out userId))
                {
                    _logger.LogError(
                        "Unable to parse UserId from register response for FranchiseeId: {FranchiseeId}",
                        @event.FranchiseeId);
                    return;
                }
            }
            else
            {
                userId = existingUser.Id;
                _logger.LogInformation(
                    "Reusing existing IAM user for FranchiseeId={FranchiseeId}, UserId={UserId}, Email={Email}",
                    @event.FranchiseeId, userId, @event.FranchiseeEmail);
            }

            var profileSynced = await _profileServiceClient.UpsertFranchiseeProfileAsync(
                userId,
                @event.FranchiseeId,
                @event.FranchiseeName,
                @event.PhoneNumber,
                @event.NationalId);
            if (!profileSynced)
            {
                _logger.LogWarning(
                    "Profile service rejected franchisee profile upsert. UserId={UserId}, FranchiseeId={FranchiseeId}",
                    userId,
                    @event.FranchiseeId);
                return;
            }

            var successEvent = new FranchiseeUserCreatedIntegrationEvent
            {
                UserId = userId,
                FranchiseeId = @event.FranchiseeId,
                FullName = @event.FranchiseeName,
                Email = @event.FranchiseeEmail,
                TemporaryPassword = temporaryPassword
            };

            await _eventBus.PublishAsync(successEvent);

            if (!string.IsNullOrWhiteSpace(temporaryPassword))
            {
                await _emailService.PublishFranchiseeWelcomeEmailAsync(@event.FranchiseeId, @event.FranchiseeEmail, @event.FranchiseeName, temporaryPassword);
            }
        }
        catch (ApiException ex) when (ex.Error == ResponseError.EmailAlreadyExists || ex.Error == ResponseError.UserAlreadyExists)
        {
            _logger.LogWarning(
                "Duplicate franchisee account creation skipped for FranchiseeId={FranchiseeId}, Email={Email}. Reason={Reason}",
                @event.FranchiseeId, @event.FranchiseeEmail, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling FranchiseContractSignedIntegrationEvent (ContractId: {ContractId})",
                @event.ContractId);
            throw;
        }
    }

    private async Task<string> GenerateUniqueUsernameAsync(string email)
    {
        var baseUsername = email.Split('@')[0].Trim().ToLowerInvariant();
        baseUsername = new string(baseUsername
            .Select(ch => char.IsLetterOrDigit(ch) || ch is '.' or '_' ? ch : '.')
            .ToArray())
            .Trim('.');

        if (string.IsNullOrWhiteSpace(baseUsername))
        {
            baseUsername = "franchisee";
        }

        var candidate = baseUsername;
        var suffix = 1;

        while (await _unitOfWork.Auth.IsHaveUserByUsername(candidate))
        {
            candidate = $"{baseUsername}{suffix++}";
        }

        return candidate;
    }

    private string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}

