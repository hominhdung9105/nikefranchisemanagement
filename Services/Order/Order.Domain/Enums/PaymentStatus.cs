namespace Order.Domain.Enums
{
    /// <summary>
    /// Payment Status following Core Flow 1
    /// </summary>
    public enum PaymentStatus : byte
    {
        /// <summary>
        /// Payment not initiated yet
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Payment completed successfully
        /// </summary>
        Paid = 2,

        /// <summary>
        /// Payment failed
        /// </summary>
        Failed = 3,

        /// <summary>
        /// Payment refunded partially
        /// </summary>
        PartiallyRefunded = 4,

        /// <summary>
        /// Payment fully refunded
        /// </summary>
        FullyRefunded = 5,

        /// <summary>
        /// Payment expired (timeout)
        /// </summary>
        Expired = 6
    }
}
