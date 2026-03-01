using Shared.EventBus.Abstractions;
using System;
using System.Collections.Generic;

namespace Shared.EventBus.Events
{
    /// <summary>
    /// Published when order is created (Core Flow 1 - Step 3)
    /// </summary>
    public class OrderPlacedIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public List<OrderItemData> Items { get; set; } = new();

        public class OrderItemData
        {
            public Guid ProductId { get; set; }
            public Guid VariantId { get; set; }
            public string SKU { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }
    }

    /// <summary>
    /// Published by Inventory when stock reserved successfully (Core Flow 1 - Step 4)
    /// </summary>
    public class StockReservedIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime ReservationExpireAt { get; set; }
    }

    /// <summary>
    /// Published by Inventory when stock reservation failed (Core Flow 1 - Step 4)
    /// </summary>
    public class StockReservationFailedIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public List<string> FailedItems { get; set; } = new();
    }

    /// <summary>
    /// Published by Payment when payment completed (Core Flow 1 - Step 7)
    /// </summary>
    public class PaymentCompletedIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid PaymentId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }
    }

    /// <summary>
    /// Published by Payment when payment failed
    /// </summary>
    public class PaymentFailedIntegrationEvent : IntegrationEvent
    {
        public Guid PaymentId { get; set; }
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Published when order status changed to Paid (Core Flow 1 - Step 8)
    /// </summary>
    public class OrderPaidIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemData> Items { get; set; } = new();

        public class OrderItemData
        {
            public Guid VariantId { get; set; }
            public string SKU { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }
    }

    /// <summary>
    /// Published when order is cancelled (Cancel Flow)
    /// </summary>
    public class OrderCancelledIntegrationEvent : IntegrationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public List<OrderItemData> Items { get; set; } = new();

        public class OrderItemData
        {
            public Guid VariantId { get; set; }
            public string SKU { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }
    }
}
