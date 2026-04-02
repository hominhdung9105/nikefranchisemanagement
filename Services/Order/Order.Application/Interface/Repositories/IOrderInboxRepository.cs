using Order.Domain.Entities;

namespace Order.Application.Interface.Repositories;

public interface IOrderInboxRepository
{
    Task<OrderInboxMessage?> GetByMessageIdAsync(Guid messageId, CancellationToken cancellationToken = default);
    Task<OrderInboxMessage> AddAsync(OrderInboxMessage entity, CancellationToken cancellationToken = default);
}
