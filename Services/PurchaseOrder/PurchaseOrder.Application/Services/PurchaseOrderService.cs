using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Repositories;
using PurchaseOrder.Application.Interface.Services;
using PurchaseOrder.Domain.Enums;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Application.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryIntegrationService _inventoryService;

        public PurchaseOrderService(
            IPurchaseOrderRepository repository, 
            IUnitOfWork unitOfWork,
            IInventoryIntegrationService inventoryService)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _inventoryService = inventoryService;
        }

        public async Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(AdminPOFilter filter)
        {
            var result = await _repository.GetPurchaseOrdersAsync(
                filter.FranchiseeId,
                filter.StoreId,
                filter.Status,
                filter.FromDate,
                filter.ToDate,
                filter.Page,
                filter.PageSize);

            var items = result.Items.Select(MapToDto);

            return new PagedResult<PurchaseOrderDto>
            {
                Items = items,
                TotalCount = result.TotalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<List<PendingDeliveryPODto>> GetPendingShippedByStoreAsync(Guid storeId)
        {
            var result = await _repository.GetPurchaseOrdersAsync(
                null,
                storeId,
                PurchaseOrderStatus.Shipped,
                null,
                null,
                1,
                500);

            return result.Items
                .OrderByDescending(x => x.ShippedAt)
                .Select(x => new PendingDeliveryPODto
                {
                    PurchaseOrderId = x.Id,
                    Code = x.Code,
                    Status = x.Status.ToString(),
                    TotalAmount = x.TotalAmount,
                    ShippedAt = x.ShippedAt
                })
                .ToList();
        }

        public async Task<bool> RejectPurchaseOrderAsync(Guid id, RejectPurchaseOrderDto request)
        {
            if (string.IsNullOrWhiteSpace(request.RejectReason))
                throw new ArgumentException("Reject reason is required.", nameof(request.RejectReason));

            var po = await _repository.GetByIdAsync(id);
            if (po == null)
                return false;

            if (po.Status != PurchaseOrderStatus.Submitted)
                throw new InvalidOperationException($"Cannot reject. Current status is {po.Status}");

            po.Status = PurchaseOrderStatus.Rejected;
            po.RejectReason = request.RejectReason;
            po.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(po);
            await _unitOfWork.SaveChangesAsync();

            // TODO: Notify Franchisee (Integration Event or Email Service Call)
            return true;
        }

        public async Task<bool> ShipPurchaseOrderAsync(Guid id)
        {
            var po = await _repository.GetByIdAsync(id);
            if (po == null)
                return false;

            if (po.Status != PurchaseOrderStatus.Approved)
                throw new InvalidOperationException($"Cannot ship. Current status is {po.Status}");

            po.Status = PurchaseOrderStatus.Shipped;
            po.ShippedAt = DateTime.UtcNow;
            po.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(po);
            await _unitOfWork.SaveChangesAsync();

            // TODO: Notify Manager (Integration Event or Notify Service Call)
            return true;
        }

        public async Task<bool> ApprovePurchaseOrderAsync(Guid id, ApprovePurchaseOrderDto request, Guid adminUserId)
        {
            var po = await _repository.GetByIdAsync(id);
            if (po == null) return false;

            if (po.Status != PurchaseOrderStatus.Submitted)
                throw new InvalidOperationException($"Cannot approve. Current status is {po.Status}");

            // Validate sub-items and update quantities
            decimal newTotalAmount = 0;
            foreach (var approvedItem in request.Items)
            {
                var item = po.Items.FirstOrDefault(i => i.Id == approvedItem.PurchaseOrderItemId);
                if (item == null)
                    throw new ArgumentException($"Item {approvedItem.PurchaseOrderItemId} not found in this PO.");

                if (approvedItem.ApprovedQuantity < 0 || approvedItem.ApprovedQuantity > item.RequestedQuantity)
                    throw new ArgumentException($"Invalid approved quantity for item {item.ProductName}. Cannot exceed {item.RequestedQuantity} or be negative.");

                item.ApprovedQuantity = approvedItem.ApprovedQuantity;
                newTotalAmount += item.ApprovedQuantity.Value * item.UnitPrice;
            }

            po.TotalAmount = newTotalAmount;
            po.Status = PurchaseOrderStatus.Approved;
            po.ApprovedBy = adminUserId;
            po.ApprovedAt = DateTime.UtcNow;
            po.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(po);
            await _unitOfWork.SaveChangesAsync();

            // TODO: Notify Franchisee & Manager
            return true;
        }

        public async Task<bool> DeliverPurchaseOrderAsync(Guid id, DeliverPurchaseOrderDto request, Guid managerStoreId)
        {
            var po = await _repository.GetByIdAsync(id);
            if (po == null) return false;

            if (po.StoreId != managerStoreId)
                throw new UnauthorizedAccessException("You are not authorized to deliver this purchase order.");

            if (po.Status != PurchaseOrderStatus.Shipped)
                throw new InvalidOperationException($"Cannot deliver. Current status is {po.Status}");

            po.Note = string.IsNullOrEmpty(po.Note) ? request.Note : po.Note + " | " + request.Note;

            var stockUpdates = new List<StockUpdateItem>();
            foreach (var deliveryItem in request.Items)
            {
                var item = po.Items.FirstOrDefault(i => i.Id == deliveryItem.PurchaseOrderItemId);
                if (item == null)
                    throw new ArgumentException($"Item {deliveryItem.PurchaseOrderItemId} not found in this PO.");

                if (item.ApprovedQuantity == null)
                    throw new InvalidOperationException($"Item {item.ProductName} was not approved properly.");

                if (deliveryItem.ReceivedQuantity < 0 || deliveryItem.ReceivedQuantity > item.ApprovedQuantity.Value)
                    throw new ArgumentException($"Invalid received quantity for item {item.ProductName}. Cannot exceed {item.ApprovedQuantity.Value}.");

                item.ReceivedQuantity = deliveryItem.ReceivedQuantity;

                if (item.ReceivedQuantity > 0)
                {
                    stockUpdates.Add(new StockUpdateItem
                    {
                        ProductVariantId = item.ProductVariantId,
                        Quantity = item.ReceivedQuantity.Value
                    });
                }
            }

            po.Status = PurchaseOrderStatus.Delivered;
            po.DeliveredAt = DateTime.UtcNow;
            po.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(po);

            // Call Inventory Service cross-api
            var inventorySuccess = await _inventoryService.AddStockAsync(po.StoreId, po.Id, stockUpdates);
            if (!inventorySuccess)
            {
                throw new Exception("Cross-service call to Inventory failed. Aborting transaction.");
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PurchaseOrderDto?> GetByIdAsync(Guid id)
        {
            var po = await _repository.GetByIdAsync(id);
            return po == null ? null : MapToDto(po);
        }

        private PurchaseOrderDto MapToDto(POEntity entity)
        {
            return new PurchaseOrderDto
            {
                Id = entity.Id,
                Code = entity.Code,
                FranchiseeId = entity.FranchiseeId,
                StoreId = entity.StoreId,
                Status = entity.Status,
                TotalAmount = entity.TotalAmount,
                CreatedAt = entity.CreatedAt,
                Note = entity.Note,
                ApprovedBy = entity.ApprovedBy,
                ApprovedAt = entity.ApprovedAt,
                ShippedAt = entity.ShippedAt,
                DeliveredAt = entity.DeliveredAt,
                RejectReason = entity.RejectReason = string.Empty,
                Items = entity.Items.Select(i => new PurchaseOrderItemDto
                {
                    Id = i.Id,
                    ProductVariantId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    SKU = i.SKU,
                    RequestedQuantity = i.RequestedQuantity,
                    ApprovedQuantity = i.ApprovedQuantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.RequestedQuantity * i.UnitPrice
                }).ToList()
            };
        }

        public async Task CreatePurchaseOrderAsync(CreatePurchaseOrderDto createDto)
        {
            var purchaseOrderId = Guid.NewGuid();
            var purchaseOrder = new POEntity
            {
                Id = purchaseOrderId,
                Code = GeneratePOCode(),
                FranchiseeId = createDto.FranchiseeId,
                StoreId = createDto.StoreId,
                Status = PurchaseOrderStatus.Submitted,
                TotalAmount = createDto.Items.Sum(i => i.RequestedQuantity * i.UnitPrice),
                CreatedAt = DateTime.UtcNow,
                Note = createDto.Note,
                Items = createDto.Items.Select(i => new PurchaseOrder.Domain.Entities.PurchaseOrderItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = purchaseOrderId,
                    ProductVariantId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    SKU = i.SKU,
                    RequestedQuantity = i.RequestedQuantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            await _repository.AddAsync(purchaseOrder);
        }

        private string GeneratePOCode()
        {
            return $"PO-{DateTime.Now:yyMMdd-HHmm}";
        }

        /// <summary>
        /// Franchisee hoặc Manager tạo yêu cầu bổ sung hàng (Purchase Order).
        /// FranchiseeId và StoreId lấy từ JWT claims (truyền vào từ Controller).
        /// </summary>
        public async Task<PurchaseOrderDto> CreateByFranchiseeAsync(CreatePurchaseOrderDto dto, Guid franchiseeId, Guid storeId)
        {
            var purchaseOrderId = Guid.NewGuid();
            var purchaseOrder = new POEntity
            {
                Id = purchaseOrderId,
                Code = GeneratePOCode(),
                FranchiseeId = franchiseeId,
                StoreId = storeId,
                Status = PurchaseOrderStatus.Submitted,
                TotalAmount = dto.Items.Sum(i => i.RequestedQuantity * i.UnitPrice),
                CreatedAt = DateTime.UtcNow,
                Note = dto.Note,
                Items = dto.Items.Select(i => new PurchaseOrder.Domain.Entities.PurchaseOrderItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = purchaseOrderId,
                    ProductVariantId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    SKU = i.SKU,
                    RequestedQuantity = i.RequestedQuantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            await _repository.AddAsync(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(purchaseOrder);
        }

        /// <summary>
        /// Lấy toàn bộ lịch sử Purchase Order của một Franchisee (filter by status, date, paging).
        /// </summary>
        public async Task<PagedResult<PurchaseOrderDto>> GetByFranchiseeAsync(Guid franchiseeId, AdminPOFilter filter)
        {
            var result = await _repository.GetPurchaseOrdersAsync(
                franchiseeId,
                filter.StoreId,
                filter.Status,
                filter.FromDate,
                filter.ToDate,
                filter.Page,
                filter.PageSize);

            return new PagedResult<PurchaseOrderDto>
            {
                Items = result.Items.Select(MapToDto),
                TotalCount = result.TotalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }
    }
}
