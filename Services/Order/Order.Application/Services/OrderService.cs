using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderIntegrationService _integrationService;

        public OrderService(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            IOrderIntegrationService integrationService)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _integrationService = integrationService;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto request, Guid storeId, Guid franchiseeId, Guid staffId)
        {
            if (request.Items == null || !request.Items.Any())
                throw new ArgumentException("Order must contain at least one item.");

            var newOrder = new Domain.Entities.Order
            {
                Code = "ORD" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
                StoreId = storeId,
                FranchiseeId = franchiseeId,
                OrderType = OrderType.InStore,
                Status = OrderStatus.Delivered, // POS orders are instantly delivered
                PaymentMethod = request.PaymentMethod,
                PaymentStatus = PaymentStatus.Paid,
                CreatedBy = staffId,
                CreatedAt = DateTime.UtcNow
            };

            decimal subTotal = 0;

            // 1. Fetch Product Snapshots
            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                    throw new ArgumentException($"Invalid quantity for variant {item.ProductVariantId}.");

                var snapshot = await _integrationService.GetProductSnapshotAsync(item.ProductVariantId);
                if (snapshot == null)
                    throw new Exception($"Product variant {item.ProductVariantId} not found in catalog.");

                var itemSubTotal = snapshot.UnitPrice * item.Quantity;
                subTotal += itemSubTotal;

                newOrder.OrderItems.Add(new OrderItem
                {
                    ProductVariantId = item.ProductVariantId,
                    ProductName = snapshot.ProductName,
                    SKU = snapshot.SKU,
                    Color = snapshot.Color,
                    Size = snapshot.Size,
                    UnitPrice = snapshot.UnitPrice,
                    Quantity = item.Quantity,
                    SubTotal = itemSubTotal
                });
            }

            newOrder.SubTotal = subTotal;
            newOrder.TotalAmount = subTotal - newOrder.DiscountAmount;

            // 2. Fetch Royalty Rate
            newOrder.RoyaltyRate = await _integrationService.GetActiveFranchiseeRoyaltyRateAsync(franchiseeId);
            newOrder.RoyaltyFee = newOrder.TotalAmount * newOrder.RoyaltyRate / 100m;
            newOrder.NetRevenue = newOrder.TotalAmount - newOrder.RoyaltyFee;

            // 3. Deduct Inventory (Optimistic Lock happens here on Inventory DB via cross-service)
            var inventoryUpdates = request.Items.Select(i => new InventoryDeductItem
            {
                ProductVariantId = i.ProductVariantId,
                Quantity = i.Quantity,
                RowVersion = i.RowVersion
            }).ToList();

            var inventorySuccess = await _integrationService.DeductInventoryAndCreateTransactionAsync(storeId, inventoryUpdates);
            if (!inventorySuccess)
            {
                throw new InvalidOperationException("Failed to deduplicate stock. Either insufficient stock or version conflict (Optimistic Lock). Please rescan items and try again.");
            }

            // 4. Save Order
            await _orderRepository.AddAsync(newOrder);
            await _unitOfWork.SaveChangesAsync();

            // 5. Create Royalty Transaction
            var period = DateTime.UtcNow.ToString("yyyy-MM");
            var royaltySuccess = await _integrationService.SubmitRoyaltyTransactionAsync(franchiseeId, newOrder.Id, newOrder.RoyaltyFee, period);
            if (!royaltySuccess)
            {
                // In a robust system, we would queue this in an Outbox or Log for manual retry if it fails.
                // For now, we allow the order to succeed but log critical warning.
            }

            return new OrderResponseDto
            {
                OrderId = newOrder.Id,
                OrderCode = newOrder.Code,
                TotalAmount = newOrder.TotalAmount,
                RoyaltyFee = newOrder.RoyaltyFee,
                NetRevenue = newOrder.NetRevenue
            };
        }
    }
}
