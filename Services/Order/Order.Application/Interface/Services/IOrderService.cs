using Order.Application.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Application.Interface.Services
{
    public interface IOrderService
    {
        /// <summary>
        /// Checkout: Create order from cart with Pre-Validation (Core Flow 1 - Step 0-2)
        /// </summary>
        Task<CheckoutResponse> CheckoutAsync(CheckoutRequest request);

        /// <summary>
        /// Get order by ID
        /// </summary>
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId);

        /// <summary>
        /// Get orders by customer ID
        /// </summary>
        Task<List<OrderDto>> GetOrdersByCustomerIdAsync(Guid customerId);

        /// <summary>
        /// Get orders by store ID (for staff/manager)
        /// </summary>
        Task<List<OrderDto>> GetOrdersByStoreIdAsync(Guid storeId);

        /// <summary>
        /// Cancel order (before payment)
        /// </summary>
        Task<bool> CancelOrderAsync(Guid orderId, Guid userId);

        /// <summary>
        /// Update order status (for staff)
        /// </summary>
        Task<bool> UpdateOrderStatusAsync(Guid orderId, string status);
    }
}
