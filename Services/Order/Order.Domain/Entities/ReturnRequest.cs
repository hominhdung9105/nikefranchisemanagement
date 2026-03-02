using System;
using System.Collections.Generic;
using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public class ReturnRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        
        // Cross-service reference to UserProfile.CustomerProfiles (no physical FK)
        public Guid CustomerId { get; set; }
        
        public ReturnRequestStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
        public decimal? RefundAmount { get; set; }
        public string? ReturnMethod { get; set; }
        public string? Images { get; set; } // JSON array of image URLs
        
        // Cross-service reference to IAM.Users (no physical FK)
        public Guid? VerifiedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Order Order { get; set; } = null!;
        public ICollection<ReturnRequestItem> ReturnRequestItems { get; set; } = new List<ReturnRequestItem>();
    }
}
