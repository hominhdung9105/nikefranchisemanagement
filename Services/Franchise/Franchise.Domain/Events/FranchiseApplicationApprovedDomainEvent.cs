namespace Franchise.Domain.Events;

public sealed record FranchiseApplicationApprovedDomainEvent(
    Guid ApplicationId,
    Guid ApprovedBy,
    DateTime ApprovedAtUtc);
