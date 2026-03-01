using System;

namespace Inventory.Domain.Entities
{
    /// <summary>
    /// Idempotency table to prevent duplicate event processing
    /// Critical for Core Flow 1 reliability
    /// </summary>
    public class ProcessedEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// EventId from IntegrationEvent (unique per event)
        /// </summary>
        public Guid EventId { get; set; }

        /// <summary>
        /// Type of event (e.g., "OrderPlacedIntegrationEvent")
        /// </summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// When this event was processed
        /// </summary>
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Additional data for debugging (e.g., OrderId, OrderNumber)
        /// </summary>
        public string? Metadata { get; set; }
    }
}
