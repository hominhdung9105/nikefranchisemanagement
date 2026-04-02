using Microsoft.EntityFrameworkCore;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Entities;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Repositories;

public class PaymentOutboxRepository(PaymentDbContext context) : IPaymentOutboxRepository
{
    public async Task<bool> ExistsForAggregateAsync(
        string aggregateType,
        Guid aggregateId,
        string messageType,
        CancellationToken cancellationToken = default)
        => await context.PaymentOutboxMessages.AnyAsync(
            x => x.AggregateType == aggregateType
                 && x.AggregateId == aggregateId
                 && x.Type == messageType,
            cancellationToken);

    public async Task<PaymentOutboxMessage> AddAsync(PaymentOutboxMessage entity, CancellationToken cancellationToken = default)
    {
        await context.PaymentOutboxMessages.AddAsync(entity, cancellationToken);
        return entity;
    }

    public async Task<IReadOnlyList<PaymentOutboxMessage>> GetPendingAsync(int batchSize, CancellationToken cancellationToken = default)
        => await context.PaymentOutboxMessages
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.CreatedAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

    public Task UpdateAsync(PaymentOutboxMessage entity, CancellationToken cancellationToken = default)
    {
        context.PaymentOutboxMessages.Update(entity);
        return Task.CompletedTask;
    }
}
