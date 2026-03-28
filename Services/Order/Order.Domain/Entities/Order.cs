using System;
using System.Collections.Generic;
using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        
        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }
        
        // Cross-service reference to Franchise.Franchisees (no physical FK)
        public Guid FranchiseeId { get; set; }
        
        public OrderType OrderType { get; set; } = OrderType.InStore;
        public OrderStatus Status { get; set; } = OrderStatus.Delivered;
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Paid;
        
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal TotalAmount { get; set; }
        
        // Royalty calculation (snapshot from active FranchiseContract)
        public decimal RoyaltyRate { get; set; }
        public decimal RoyaltyFee { get; set; }
        public decimal NetRevenue { get; set; }
        
        // Cross-service reference to IAM.Users - Staff (no physical FK)
        public Guid CreatedBy { get; set; }
        
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
