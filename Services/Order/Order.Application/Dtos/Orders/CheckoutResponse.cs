using System;

namespace Order.Application.Dtos.Orders
{
    /// <summary>
    /// Response after successful checkout.
    /// For online payments, call POST /api/payments/vnpay/create with OrderId to get PaymentUrl.
    /// </summary>
    public class CheckoutResponse
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
