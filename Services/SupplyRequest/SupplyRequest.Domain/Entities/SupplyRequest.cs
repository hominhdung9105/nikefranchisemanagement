using System;
using System.Collections.Generic;
using SupplyRequest.Domain.Enums;

namespace SupplyRequest.Domain.Entities
{
    public class SupplyRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        
        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }
        
        // Cross-service reference to IAM.Users - Staff (no physical FK)
        public Guid RequesterId { get; set; }
        
        public SupplyRequestStatus Status { get; set; }
        
        // Cross-service reference to IAM.Users - Manager (no physical FK)
        public Guid? ApprovedBy { get; set; }
        public Guid? RejectedBy { get; set; }
        public string? RejectReason { get; set; }
        
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<SupplyRequestItem> Items { get; set; } = new List<SupplyRequestItem>();
    }
}
