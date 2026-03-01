namespace Order.Domain.Enums
{
    /// <summary>
    /// Order Status following Core Flow 1
    /// State transitions:
    /// Pending -> PaymentPending -> Paid -> Completed
    /// Pending/PaymentPending -> Cancelled
    /// Pending/PaymentPending -> Failed
    /// </summary>
    public enum OrderStatus : byte
    {
        /// <summary>
        /// Order created, waiting for stock reservation
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Stock reserved, waiting for payment
        /// </summary>
        PaymentPending = 2,

        /// <summary>
        /// Payment completed, waiting for fulfillment
        /// </summary>
        Paid = 3,

        /// <summary>
        /// Staff confirmed order (for manual approval flow)
        /// </summary>
        Confirmed = 4,

        /// <summary>
        /// Order is being prepared
        /// </summary>
        Processing = 5,

        /// <summary>
        /// Ready for pickup (offline sale)
        /// </summary>
        ReadyForPickup = 6,

        /// <summary>
        /// Order shipped to customer
        /// </summary>
        Shipped = 7,

        /// <summary>
        /// Order delivered successfully
        /// </summary>
        Delivered = 8,

        /// <summary>
        /// Order completed (final state)
        /// </summary>
        Completed = 9,

        /// <summary>
        /// Order cancelled before payment
        /// </summary>
        Cancelled = 10,

        /// <summary>
        /// Order failed (stock failed, payment failed)
        /// </summary>
        Failed = 11,

        /// <summary>
        /// Customer requested return
        /// </summary>
        ReturnRequested = 12,

        /// <summary>
        /// Return approved, waiting for refund
        /// </summary>
        ReturnApproved = 13,

        /// <summary>
        /// Return rejected
        /// </summary>
        ReturnRejected = 14,

        /// <summary>
        /// Order returned and refunded
        /// </summary>
        Refunded = 15
    }
}
