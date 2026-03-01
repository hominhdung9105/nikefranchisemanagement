using System;

namespace Payment.Domain.Entities
{
    /// <summary>
    /// Idempotency table for Payment Service (Core Flow 1 - Step 6)
    /// Prevents duplicate processing of OrderPlaced events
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
        /// Additional data for debugging (e.g., OrderId, PaymentId)
        /// </summary>
        public string? Metadata { get; set; }
    }
}
