using Franchise.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Franchise.Application.DomainEventHandlers;

public class ContractSignedDomainEventHandler
{
    private readonly ILogger<ContractSignedDomainEventHandler> _logger;

    public ContractSignedDomainEventHandler(ILogger<ContractSignedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleAsync(ContractSignedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handled domain event ContractSignedDomainEvent: ContractId={ContractId}, FranchiseeId={FranchiseeId}",
            domainEvent.ContractId,
            domainEvent.FranchiseeId);

        return Task.CompletedTask;
    }
}
