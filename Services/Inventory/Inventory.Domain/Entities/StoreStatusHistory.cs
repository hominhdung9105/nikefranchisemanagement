using System;
using Inventory.Domain.Enums;

namespace Inventory.Domain.Entities
{
    public class StoreStatusHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StoreId { get; set; }

        /// <summary>Null for the first history entry (initial creation)</summary>
        public StoreStatus? FromStatus { get; set; }

        public StoreStatus ToStatus { get; set; }
        public string? Note { get; set; }

        // Cross-service reference to IAM.Users (Admin who changed the status)
        public Guid ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Store Store { get; set; } = null!;
    }
}
