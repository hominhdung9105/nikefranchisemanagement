using Payment.Application.Interface.Repositories;
using Payment.Domain.Entities;
using Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Repositories
{
    public class ProcessedEventRepository : IProcessedEventRepository
    {
        private readonly PaymentDbContext _context;

        public ProcessedEventRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsEventProcessedAsync(Guid eventId)
        {
            return await _context.ProcessedEvents
                .AnyAsync(e => e.EventId == eventId);
        }

        public async Task MarkEventAsProcessedAsync(Guid eventId, string eventType, string? metadata = null)
        {
            var processedEvent = new ProcessedEvent
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                EventType = eventType,
                ProcessedAt = DateTime.UtcNow,
                Metadata = metadata
            };

            await _context.ProcessedEvents.AddAsync(processedEvent);
        }

        public async Task<ProcessedEvent?> GetByEventIdAsync(Guid eventId)
        {
            return await _context.ProcessedEvents
                .FirstOrDefaultAsync(e => e.EventId == eventId);
        }
    }
}
