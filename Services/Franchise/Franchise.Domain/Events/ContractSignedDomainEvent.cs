namespace Franchise.Domain.Events;

public sealed record ContractSignedDomainEvent(
    Guid ContractId,
    Guid FranchiseeId,
    DateTime SignedAtUtc);
