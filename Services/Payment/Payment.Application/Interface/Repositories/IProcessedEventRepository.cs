using Payment.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Payment.Application.Interface.Repositories
{
    public interface IProcessedEventRepository
    {
        Task<bool> IsEventProcessedAsync(Guid eventId);
        Task MarkEventAsProcessedAsync(Guid eventId, string eventType, string? metadata = null);
        Task<ProcessedEvent?> GetByEventIdAsync(Guid eventId);
    }
}
