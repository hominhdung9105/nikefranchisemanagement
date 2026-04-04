using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;

namespace Franchise.Application.IntegrationEventHandlers;

public class FranchiseApplicationApprovedIntegrationEventHandler
    : IIntegrationEventHandler<FranchiseApplicationApprovedIntegrationEvent>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly IEmailService _emailService;
    private readonly ILogger<FranchiseApplicationApprovedIntegrationEventHandler> _logger;

    public FranchiseApplicationApprovedIntegrationEventHandler(
        IFranchiseApplicationRepository applicationRepo,
        IProfileServiceClient profileServiceClient,
        IEmailService emailService,
        ILogger<FranchiseApplicationApprovedIntegrationEventHandler> logger)
    {
        _applicationRepo = applicationRepo;
        _profileServiceClient = profileServiceClient;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(FranchiseApplicationApprovedIntegrationEvent @event)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(@event.ApplicationId);
        if (application == null)
        {
            _logger.LogWarning(
                "Skip consultant assignment because application was not found. ApplicationId={ApplicationId}",
                @event.ApplicationId);
            return;
        }

        if (application.AssignedConsultantId.HasValue)
        {
            _logger.LogInformation(
                "Skip consultant assignment because application is already assigned. ApplicationId={ApplicationId}, ConsultantId={ConsultantId}",
                application.Id,
                application.AssignedConsultantId.Value);
            return;
        }

        var consultants = await _profileServiceClient.GetActiveConsultantProfilesByRegionAsync(
            application.PreferredRegion,
            CancellationToken.None);

        if (consultants.Count == 0)
        {
            _logger.LogWarning(
                "No active consultants found for application region. ApplicationId={ApplicationId}, Region={Region}",
                application.Id,
                application.PreferredRegion);
            return;
        }

        var bestConsultantId = Guid.Empty;
        var bestActiveCount = int.MaxValue;
        var activeCountMap = await _applicationRepo.GetConsultantActiveApplicationsCountMapAsync(
            consultants.Select(consultant => consultant.UserId).Distinct().ToList());

        foreach (var consultant in consultants)
        {
            var activeCount = activeCountMap.GetValueOrDefault(consultant.UserId, 0);
            if (activeCount >= consultant.MaxActiveApplications)
            {
                continue;
            }

            if (activeCount < bestActiveCount
                || (activeCount == bestActiveCount && consultant.UserId.CompareTo(bestConsultantId) < 0))
            {
                bestConsultantId = consultant.UserId;
                bestActiveCount = activeCount;
            }
        }

        if (bestConsultantId == Guid.Empty)
        {
            _logger.LogWarning(
                "No consultant with available capacity for application. ApplicationId={ApplicationId}, Region={Region}",
                application.Id,
                application.PreferredRegion);
            return;
        }

        var assigned = await _applicationRepo.TryAssignConsultantAsync(
            application.Id,
            bestConsultantId,
            DateTime.UtcNow);

        if (!assigned)
        {
            _logger.LogWarning(
                "Failed to assign consultant from approved application event. ApplicationId={ApplicationId}, ConsultantId={ConsultantId}",
                application.Id,
                bestConsultantId);
            return;
        }

        await _emailService.PublishConsultantAssignedAsync(
            application.Email,
            application.FullName,
            application.Code);

        _logger.LogInformation(
            "Application was auto-assigned to consultant from approved event. ApplicationId={ApplicationId}, ConsultantId={ConsultantId}",
            application.Id,
            bestConsultantId);
    }
}
