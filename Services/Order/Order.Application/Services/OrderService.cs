using Order.Application.Dtos.Orders;
using Order.Application.Interface.Services;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventBus _eventBus;
        private readonly IPaymentServiceClient _paymentServiceClient;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IUnitOfWork unitOfWork,
            IEventBus eventBus,
            IPaymentServiceClient paymentServiceClient,
            ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _eventBus = eventBus;
            _paymentServiceClient = paymentServiceClient;
            _logger = logger;
        }

        /// <summary>
        /// CORE FLOW 1 - STEP 0-3: Checkout with Pre-Validation
        /// </summary>
        public async Task<CheckoutResponse> CheckoutAsync(CheckoutRequest request)
        {
            _logger.LogInformation("Starting checkout for customer {CustomerId}", request.CustomerId);

            // STEP 0: Pre-Validation
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(request.CustomerId);
            if (cart == null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException("Cart is empty");
            }

            if (cart.IsCheckedOut)
            {
                throw new InvalidOperationException("Cart already checked out");
            }

            // Validate cart items have snapshot data
            foreach (var item in cart.CartItems)
            {
                if (string.IsNullOrEmpty(item.ProductName) || string.IsNullOrEmpty(item.SKU))
                {
                    throw new InvalidOperationException($"Cart item {item.Id} is missing snapshot data");
                }
            }

            // STEP 1: Calculate totals from snapshot data
            decimal subTotal = cart.CartItems.Sum(item => item.Price * item.Quantity);
            decimal shippingFee = 30000; // Fixed for now, should calculate based on address
            decimal tax = subTotal * 0.1m; // 10% VAT
            decimal discount = 0; // TODO: Apply promotions
            decimal totalAmount = subTotal + shippingFee + tax - discount;

            // STEP 2: Create Order (Transaction)
            Domain.Entities.Order order;
            
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                order = new Domain.Entities.Order
                {
                    Id = Guid.NewGuid(),
                    Code = GenerateOrderNumber(),
                    CustomerId = request.CustomerId,
                    StoreId = request.StoreId,
                    OrderType = OrderType.Online,
                    Status = OrderStatus.Pending,
                    PaymentMethod = request.PaymentMethod.ToLower() == "cod" ? PaymentMethod.COD : PaymentMethod.Online,
                    PaymentStatus = PaymentStatus.Pending,
                    SubTotal = subTotal,
                    DiscountAmount = discount,
                    TotalAmount = totalAmount,
                    ShipAddressLine = request.ShippingAddress,
                    RecipientPhone = request.PhoneNumber,
                    Note = request.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                // Copy cart items to order items (snapshot)
                foreach (var cartItem in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductVariantId = cartItem.ProductVariantId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Price,
                        SubTotal = cartItem.Price * cartItem.Quantity,
                        // Snapshot from cart
                        ProductId = cartItem.ProductId,
                        ProductName = cartItem.ProductName,
                        SKU = cartItem.SKU,
                        Size = cartItem.Size,
                        Color = cartItem.Color,
                        DiscountAmount = 0
                    };
                    order.OrderItems.Add(orderItem);
                }

                // Create initial status history
                order.StatusHistories.Add(new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = null,
                    ToStatus = OrderStatus.Pending,
                    ChangedAt = DateTime.UtcNow,
                    ChangedBy = request.CustomerId,
                    Note = "Order created"
                });

                await _unitOfWork.Orders.AddAsync(order);

                // STEP 2b: Freeze Cart (with RowVersion check)
                cart.IsCheckedOut = true;
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Carts.UpdateAsync(cart);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Order {OrderId} created successfully", order.Id);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to checkout for customer {CustomerId}", request.CustomerId);
                throw;
            }

            // STEP 3a: Call Payment Service to create payment record (HTTP call)
            try
            {
                var paymentCreated = await _paymentServiceClient.CreatePaymentRecordAsync(
                    order.Id,
                    order.Code,
                    order.TotalAmount,
                    order.PaymentMethod.ToString());

                if (paymentCreated)
                {
                    _logger.LogInformation("✅ Payment record created via HTTP for order {OrderId}", order.Id);
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to create payment record for order {OrderId}. User may need to retry payment.", order.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Exception creating payment record for order {OrderId}", order.Id);
                // Don't throw - order is created, payment can be retried
            }

            // STEP 3b: Publish OrderPlaced Event (for other services like Inventory)
            try
            {
                var orderPlacedEvent = new OrderPlacedIntegrationEvent
                {
                    OrderId = order.Id,
                    OrderNumber = order.Code,
                    CustomerId = order.CustomerId,
                    StoreId = order.StoreId,
                    TotalAmount = order.TotalAmount,
                    PaymentMethod = order.PaymentMethod.ToString(),
                    Items = order.OrderItems.Select(item => new OrderPlacedIntegrationEvent.OrderItemData
                    {
                        ProductId = item.ProductId,
                        VariantId = item.ProductVariantId,
                        SKU = item.SKU,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    }).ToList()
                };

                await _eventBus.PublishAsync(orderPlacedEvent);
                _logger.LogInformation("OrderPlaced event published for order {OrderId}", order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish OrderPlaced event for order {OrderId}", order.Id);
                // Don't throw - order is created, event will be retried by background job
            }

            // Return response
            // Note: For online payments, frontend should call POST /api/payments/vnpay/create to get PaymentUrl
            return new CheckoutResponse
            {
                OrderId = order.Id,
                OrderNumber = order.Code,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                PaymentMethod = order.PaymentMethod.ToString(),
                Message = order.PaymentMethod == PaymentMethod.Online
                    ? "Order created. Please proceed to payment."
                    : "Order created successfully. Waiting for stock reservation..."
            };
        }

        public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
            if (order == null) return null;

            return MapToDto(order);
        }

        public async Task<List<OrderDto>> GetOrdersByCustomerIdAsync(Guid customerId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByCustomerIdAsync(customerId);
            return orders.Select(MapToDto).ToList();
        }

        public async Task<List<OrderDto>> GetOrdersByStoreIdAsync(Guid storeId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByStoreIdAsync(storeId);
            return orders.Select(MapToDto).ToList();
        }

        public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
            if (order == null) return false;

            // Can only cancel if Pending or PaymentPending
            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.PaymentPending)
            {
                throw new InvalidOperationException($"Cannot cancel order in status {order.Status}");
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // State transition
                var oldStatus = order.Status;
                order.Status = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.UtcNow;

                order.StatusHistories.Add(new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    FromStatus = oldStatus,
                    ToStatus = OrderStatus.Cancelled,
                    ChangedAt = DateTime.UtcNow,
                    ChangedBy = userId,
                    Note = "Cancelled by customer"
                });

                await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Publish OrderCancelled event
                var cancelledEvent = new OrderCancelledIntegrationEvent
                {
                    OrderId = order.Id,
                    OrderNumber = order.Code,
                    StoreId = order.StoreId,
                    Reason = "Cancelled by customer",
                    Items = order.OrderItems.Select(item => new OrderCancelledIntegrationEvent.OrderItemData
                    {
                        VariantId = item.ProductVariantId,
                        SKU = item.SKU,
                        Quantity = item.Quantity
                    }).ToList()
                };

                await _eventBus.PublishAsync(cancelledEvent);
                _logger.LogInformation("Order {OrderId} cancelled successfully", orderId);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to cancel order {OrderId}", orderId);
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            if (!Enum.TryParse<OrderStatus>(status, out var newStatus))
            {
                throw new ArgumentException($"Invalid status: {status}");
            }

            var oldStatus = order.Status;
            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;

            order.StatusHistories.Add(new OrderStatusHistory
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                FromStatus = oldStatus,
                ToStatus = newStatus,
                ChangedAt = DateTime.UtcNow,
                Note = $"Status updated by staff"
            });

            await _unitOfWork.Orders.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private string GenerateOrderNumber()
        {
            return $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
        }

        private OrderDto MapToDto(Domain.Entities.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.Code,
                CustomerId = order.CustomerId,
                StoreId = order.StoreId,
                StoreName = "", // TODO: Get from Inventory Service
                Status = order.Status.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                PaymentMethod = order.PaymentMethod.ToString(),
                SubTotal = order.SubTotal,
                ShippingFee = 30000, // TODO: Calculate properly
                Tax = order.SubTotal * 0.1m,
                Discount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                ShippingAddress = order.ShipAddressLine ?? "",
                PhoneNumber = order.RecipientPhone,
                Notes = order.Note,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    VariantId = item.ProductVariantId,
                    SKU = item.SKU,
                    Size = item.Size,
                    Color = item.Color,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = item.SubTotal
                }).ToList()
            };
        }
    }
}
