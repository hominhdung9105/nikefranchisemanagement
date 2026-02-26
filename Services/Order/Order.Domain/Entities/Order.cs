using System;
using System.Collections.Generic;
using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        
        // Cross-service reference to UserProfile.CustomerProfiles (no physical FK)
        public Guid CustomerId { get; set; }
        
        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }
        
        public OrderType OrderType { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string? PaymentTransactionId { get; set; }
        
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal TotalAmount { get; set; }
        
        // Snapshot địa chỉ giao hàng (không FK sang UserProfile.Addresses)
        public string? ShipAddressLine { get; set; }
        public string? ShipCity { get; set; }
        public string? ShipPostalCode { get; set; }
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
        
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();
        public ICollection<OrderStatusHistory> StatusHistories { get; set; } = new List<OrderStatusHistory>();
    }
}
