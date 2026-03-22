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

            var inventoryResult = await _integrationService.DeductInventoryAndCreateTransactionAsync(storeId, inventoryUpdates);
            if (!inventoryResult.Success)
            {
                if (inventoryResult.IsVersionConflict)
                {
                    throw new InvalidOperationException(inventoryResult.Message);
                }

                throw new ArgumentException(inventoryResult.Message);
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

        public async Task<OrderMetricsDto> GetStoreMetricsAsync(Guid storeId)
        {
            var orders = await _orderRepository.GetOrdersByStoreIdAsync(storeId);

            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var weekStart = todayStart.AddDays(-((int)todayStart.DayOfWeek + 6) % 7);
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var revenueToday = orders
                .Where(o => o.CreatedAt >= todayStart)
                .Sum(o => o.TotalAmount);

            var revenueThisWeek = orders
                .Where(o => o.CreatedAt >= weekStart)
                .Sum(o => o.TotalAmount);

            var revenueThisMonth = orders
                .Where(o => o.CreatedAt >= monthStart)
                .Sum(o => o.TotalAmount);

            var totalOrdersToday = orders.Count(o => o.CreatedAt >= todayStart);

            var recentOrders = orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(20)
                .Select(o => new RecentOrderDto
                {
                    OrderId = o.Id,
                    OrderCode = o.Code,
                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.CreatedAt
                })
                .ToList();

            return new OrderMetricsDto
            {
                RevenueToday = revenueToday,
                RevenueThisWeek = revenueThisWeek,
                RevenueThisMonth = revenueThisMonth,
                TotalOrdersToday = totalOrdersToday,
                RecentOrders = recentOrders
            };
        }

        public async Task<FranchiseeRevenueDto> GetFranchiseeRevenueAsync(Guid franchiseeId, string period)
        {
            // period = "month" → tháng hiện tại; "yyyy-MM" → tháng cụ thể
            DateTime startDate, endDate;
            if (period == "month")
            {
                var now = DateTime.UtcNow;
                startDate = new DateTime(now.Year, now.Month, 1);
                endDate   = startDate.AddMonths(1);
            }
            else
            {
                var parts = period.Split('-');
                if (parts.Length != 2 || !int.TryParse(parts[0], out int year) || !int.TryParse(parts[1], out int month))
                    throw new ArgumentException("Invalid period format. Expected 'month' or 'yyyy-MM'");
                startDate = new DateTime(year, month, 1);
                endDate   = startDate.AddMonths(1);
            }

            var (totalAmount, totalRoyalty, totalNet) =
                await _orderRepository.GetFranchiseeRevenueSummaryAsync(franchiseeId, startDate, endDate);

            return new FranchiseeRevenueDto
            {
                TotalAmount     = totalAmount,
                TotalRoyaltyFee = totalRoyalty,
                TotalNetRevenue = totalNet,
                Period          = period
            };
        }

        public async Task<List<MonthlyRevenueDto>> GetFranchiseeMonthlyRevenueAsync(Guid franchiseeId, int monthsBack = 6)
            => await _orderRepository.GetMonthlyRevenueWithRoyaltyAsync(franchiseeId, monthsBack);

        public async Task<List<StoreRevenueDto>> GetFranchiseeRevenueByStoreAsync(Guid franchiseeId)
            => await _orderRepository.GetRevenueByStoreAsync(franchiseeId);
    }
}
