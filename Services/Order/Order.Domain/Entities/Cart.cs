using System;
using System.Collections.Generic;

namespace Order.Domain.Entities
{
    public class Cart
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Cross-service reference to UserProfile.CustomerProfiles (no physical FK)
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Indicates if cart has been checked out (frozen)
        /// Core Flow 1 - Step 2: Freeze Cart after creating Order
        /// </summary>
        public bool IsCheckedOut { get; set; } = false;

        /// <summary>
        /// For optimistic concurrency control
        /// Core Flow 1 - Step 1: Prevent race conditions
        /// </summary>
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
