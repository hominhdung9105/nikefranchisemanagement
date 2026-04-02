using Payment.Domain.Entities;

namespace Payment.Application.Interface.Repositories;

public interface IPaymentOutboxRepository
{
    Task<bool> ExistsForAggregateAsync(string aggregateType, Guid aggregateId, string messageType, CancellationToken cancellationToken = default);
    Task<PaymentOutboxMessage> AddAsync(PaymentOutboxMessage entity, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentOutboxMessage>> GetPendingAsync(int batchSize, CancellationToken cancellationToken = default);
    Task UpdateAsync(PaymentOutboxMessage entity, CancellationToken cancellationToken = default);
}
