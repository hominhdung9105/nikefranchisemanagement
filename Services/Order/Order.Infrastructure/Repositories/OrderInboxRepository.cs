using Microsoft.EntityFrameworkCore;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure.Repositories;

public class OrderInboxRepository(OrderDbContext context) : IOrderInboxRepository
{
    public async Task<OrderInboxMessage?> GetByMessageIdAsync(Guid messageId, CancellationToken cancellationToken = default)
        => await context.OrderInboxMessages.FirstOrDefaultAsync(x => x.MessageId == messageId, cancellationToken);

    public async Task<OrderInboxMessage> AddAsync(OrderInboxMessage entity, CancellationToken cancellationToken = default)
    {
        await context.OrderInboxMessages.AddAsync(entity, cancellationToken);
        return entity;
    }
}
