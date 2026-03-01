using System;

namespace Inventory.Domain.Entities
{
    /// <summary>
    /// Tracks stock reservations for orders (Core Flow 1 - Step 4)
    /// Reservations expire after 15 minutes if not confirmed
    /// </summary>
    public class StockReservation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Cross-service reference to Order.Orders (no physical FK)
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Order number for tracking
        /// </summary>
        public string OrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Product variant being reserved
        /// </summary>
        public Guid ProductVariantId { get; set; }

        /// <summary>
        /// SKU for display/logging
        /// </summary>
        public string SKU { get; set; } = string.Empty;

        /// <summary>
        /// Store where stock is reserved
        /// </summary>
        public Guid StoreId { get; set; }

        /// <summary>
        /// Quantity reserved
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// When this reservation was created
        /// </summary>
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When this reservation expires (typically 15 minutes after ReservedAt)
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// When this reservation was completed/released
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Status of reservation
        /// </summary>
        public ReservationStatus Status { get; set; } = ReservationStatus.Active;

        // Navigation property
        public Store Store { get; set; } = null!;
    }

    public enum ReservationStatus : byte
    {
        /// <summary>
        /// Stock is actively reserved
        /// </summary>
        Active = 1,

        /// <summary>
        /// Reservation completed (order paid, stock deducted)
        /// </summary>
        Completed = 2,

        /// <summary>
        /// Reservation released (order cancelled or expired)
        /// </summary>
        Released = 3,

        /// <summary>
        /// Reservation expired automatically (by background job)
        /// </summary>
        Expired = 4
    }
}
