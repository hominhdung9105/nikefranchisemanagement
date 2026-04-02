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
    private readonly IEventBus _eventBus;
    private readonly IIamEmailService _emailService;
    private readonly ILogger<FranchiseContractSignedIntegrationEventHandler> _logger;

    public FranchiseContractSignedIntegrationEventHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        IIamEmailService emailService,
        ILogger<FranchiseContractSignedIntegrationEventHandler> logger)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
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

            var existingProfile = await _unitOfWork.FranchiseeProfiles.GetByFranchiseeIdAsync(@event.FranchiseeId);
            if (existingProfile != null)
            {
                _logger.LogInformation(
                    "FranchiseeProfile already exists for FranchiseeId={FranchiseeId}. Skipping duplicate account creation.",
                    @event.FranchiseeId);
                return;
            }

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

            var existingProfileByUser = await _unitOfWork.FranchiseeProfiles.GetByUserIdAsync(userId);
            if (existingProfileByUser != null)
            {
                if (existingProfileByUser.FranchiseeId != @event.FranchiseeId)
                {
                    _logger.LogError(
                        "UserId={UserId} is already linked to FranchiseeId={ExistingFranchiseeId}; cannot relink to FranchiseeId={FranchiseeId}.",
                        userId, existingProfileByUser.FranchiseeId, @event.FranchiseeId);
                    return;
                }

                _logger.LogInformation(
                    "FranchiseeProfile already linked for UserId={UserId}, FranchiseeId={FranchiseeId}.",
                    userId, @event.FranchiseeId);
            }
            else
            {
                var profile = new FranchiseeProfile
                {
                    UserId = userId,
                    FranchiseeId = @event.FranchiseeId,
                    FullName = @event.FranchiseeName,
                    PhoneNumber = string.IsNullOrWhiteSpace(@event.PhoneNumber) ? null : @event.PhoneNumber,
                    NationalId = string.IsNullOrWhiteSpace(@event.NationalId) ? null : @event.NationalId,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.FranchiseeProfiles.AddAsync(profile);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation(
                    "FranchiseeProfile created. UserId={UserId}, FranchiseeId={FranchiseeId}",
                    userId, @event.FranchiseeId);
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

