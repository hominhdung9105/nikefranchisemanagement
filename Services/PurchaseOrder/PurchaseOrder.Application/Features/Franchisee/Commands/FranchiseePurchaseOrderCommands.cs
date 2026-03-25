using MediatR;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Application.Features.Common;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Common.Mappings;
using PurchaseOrder.Domain.Entities;
using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Application.Features.Franchisee.Commands;

public record CreateFranchiseePurchaseOrderCommand(Guid FranchiseeId, Guid StoreId, CreatePurchaseOrderRequest Request) : IRequest<PurchaseOrderDto>;

public class CreateFranchiseePurchaseOrderCommandHandler
    : IRequestHandler<CreateFranchiseePurchaseOrderCommand, PurchaseOrderDto>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IProductCatalogService _productCatalogService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFranchiseePurchaseOrderCommandHandler(
        IPurchaseOrderRepository repository,
        IProductCatalogService productCatalogService,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _productCatalogService = productCatalogService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto> Handle(CreateFranchiseePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        PurchaseOrderCommandRules.ValidateCreateRequest(request.StoreId, request.Request.Items);

        var utcNow = DateTime.UtcNow;
        var itemSnapshots = await PurchaseOrderCommandRules.BuildItemSnapshotsAsync(
            request.Request.Items,
            _productCatalogService,
            allowZeroQuantity: false,
            cancellationToken);

        var existingPurchaseOrder = await _repository.GetLatestSubmittedByStoreAsync(
            request.FranchiseeId,
            request.StoreId,
            utcNow.Subtract(PurchaseOrderRules.EditableWindow));

        if (existingPurchaseOrder != null && PurchaseOrderRules.CanEdit(existingPurchaseOrder, utcNow))
        {
            PurchaseOrderCommandRules.MergeIntoExistingPurchaseOrder(
                existingPurchaseOrder,
                itemSnapshots,
                request.Request.Note,
                utcNow);

            await _repository.UpdateAsync(existingPurchaseOrder);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return existingPurchaseOrder.ToDto();
        }

        var purchaseOrder = PurchaseOrderMappings.CreateSubmittedOrder(
            request.Request.Note,
            itemSnapshots,
            request.FranchiseeId,
            request.StoreId);

        await _repository.AddAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

public record UpdateFranchiseePurchaseOrderCommand(Guid Id, Guid FranchiseeId, Guid StoreId, UpdatePurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto?>;

public class UpdateFranchiseePurchaseOrderCommandHandler
    : IRequestHandler<UpdateFranchiseePurchaseOrderCommand, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IProductCatalogService _productCatalogService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFranchiseePurchaseOrderCommandHandler(
        IPurchaseOrderRepository repository,
        IProductCatalogService productCatalogService,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _productCatalogService = productCatalogService;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto?> Handle(UpdateFranchiseePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        PurchaseOrderCommandRules.ValidateUpdateRequest(request.StoreId, request.Request.Items);

        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return null;

        if (purchaseOrder.FranchiseeId != request.FranchiseeId || purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to edit this purchase order.");

        var utcNow = DateTime.UtcNow;
        if (!PurchaseOrderRules.CanEdit(purchaseOrder, utcNow))
            throw new InvalidOperationException("This purchase order can only be edited within 60 minutes after it was created.");

        var itemSnapshots = await PurchaseOrderCommandRules.BuildItemSnapshotsAsync(
            request.Request.Items,
            _productCatalogService,
            allowZeroQuantity: true,
            cancellationToken);

        PurchaseOrderCommandRules.ReplacePurchaseOrderItems(
            purchaseOrder,
            itemSnapshots,
            request.Request.Note,
            utcNow);

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

public record ApproveManagerPurchaseOrderCommand(Guid Id, Guid FranchiseeId, Guid StoreId) : IRequest<PurchaseOrderDto?>;

public class ApproveManagerPurchaseOrderCommandHandler
    : IRequestHandler<ApproveManagerPurchaseOrderCommand, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveManagerPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto?> Handle(ApproveManagerPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return null;

        if (purchaseOrder.FranchiseeId != request.FranchiseeId || purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to approve this purchase order.");

        if (purchaseOrder.Status != global::PurchaseOrder.Domain.Enums.PurchaseOrderStatus.PendingFranchiseeApproval)
            throw new InvalidOperationException($"Cannot approve. Current status is {purchaseOrder.Status}");

        purchaseOrder.Status = global::PurchaseOrder.Domain.Enums.PurchaseOrderStatus.Submitted;
        purchaseOrder.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

public record RejectManagerPurchaseOrderCommand(Guid Id, Guid FranchiseeId, Guid StoreId, RejectPurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto?>;

public class RejectManagerPurchaseOrderCommandHandler
    : IRequestHandler<RejectManagerPurchaseOrderCommand, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectManagerPurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto?> Handle(RejectManagerPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Request.RejectReason))
            throw new ArgumentException("Reject reason is required.");

        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return null;

        if (purchaseOrder.FranchiseeId != request.FranchiseeId || purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to reject this purchase order.");

        if (purchaseOrder.Status != global::PurchaseOrder.Domain.Enums.PurchaseOrderStatus.PendingFranchiseeApproval)
            throw new InvalidOperationException($"Cannot reject. Current status is {purchaseOrder.Status}");

        purchaseOrder.Status = global::PurchaseOrder.Domain.Enums.PurchaseOrderStatus.Rejected;
        purchaseOrder.RejectReason = request.Request.RejectReason.Trim();
        purchaseOrder.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

public record CancelFranchiseePurchaseOrderCommand(Guid Id, Guid FranchiseeId, Guid StoreId, CancelPurchaseOrderRequest Request)
    : IRequest<PurchaseOrderDto?>;

public class CancelFranchiseePurchaseOrderCommandHandler
    : IRequestHandler<CancelFranchiseePurchaseOrderCommand, PurchaseOrderDto?>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelFranchiseePurchaseOrderCommandHandler(IPurchaseOrderRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PurchaseOrderDto?> Handle(CancelFranchiseePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Request.CancelReason))
            throw new ArgumentException("Cancel reason is required.");

        var purchaseOrder = await _repository.GetByIdAsync(request.Id);
        if (purchaseOrder == null)
            return null;

        if (purchaseOrder.FranchiseeId != request.FranchiseeId || purchaseOrder.StoreId != request.StoreId)
            throw new UnauthorizedAccessException("You are not authorized to cancel this purchase order.");

        var utcNow = DateTime.UtcNow;
        if (!PurchaseOrderRules.CanEdit(purchaseOrder, utcNow))
            throw new InvalidOperationException("This purchase order can only be cancelled within 60 minutes after it was created and while it is still Submitted.");

        purchaseOrder.Status = PurchaseOrderStatus.CancelledByFranchisee;
        purchaseOrder.CancelReason = request.Request.CancelReason.Trim();
        purchaseOrder.UpdatedAt = utcNow;

        await _repository.UpdateAsync(purchaseOrder);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return purchaseOrder.ToDto();
    }
}

internal static class PurchaseOrderCommandRules
{
    internal static void ValidateCreateRequest(Guid storeId, IReadOnlyCollection<POItemCreateDto>? items)
    {
        ValidateRequest(storeId, items, allowZeroQuantity: false);
    }

    internal static void ValidateUpdateRequest(Guid storeId, IReadOnlyCollection<POItemCreateDto>? items)
    {
        ValidateRequest(storeId, items, allowZeroQuantity: true);
    }

    internal static async Task<List<PurchaseOrderItemSnapshotDto>> BuildItemSnapshotsAsync(
        IReadOnlyCollection<POItemCreateDto> items,
        IProductCatalogService productCatalogService,
        bool allowZeroQuantity,
        CancellationToken cancellationToken)
    {
        var normalizedItems = items
            .GroupBy(item => item.ProductVariantId)
            .Select(group => new
            {
                ProductVariantId = group.Key,
                RequestedQuantity = group.Sum(item => item.RequestedQuantity)
            })
            .Where(item => allowZeroQuantity ? item.RequestedQuantity >= 0 : item.RequestedQuantity > 0)
            .ToList();

        if (normalizedItems.Count == 0)
            throw new ArgumentException("At least one item with quantity greater than 0 is required.");

        var snapshotTasks = normalizedItems.Select(async item =>
        {
            var variant = await productCatalogService.GetVariantSnapshotAsync(item.ProductVariantId, cancellationToken);
            if (variant == null)
                throw new ArgumentException($"Product variant {item.ProductVariantId} was not found.");

            if (!variant.IsActive)
                throw new InvalidOperationException($"Product variant {item.ProductVariantId} is inactive and cannot be ordered.");

            return new PurchaseOrderItemSnapshotDto
            {
                ProductVariantId = variant.Id,
                ProductName = variant.ProductName,
                SKU = variant.SKU,
                RequestedQuantity = item.RequestedQuantity,
                UnitPrice = variant.UnitPrice
            };
        });

        return (await Task.WhenAll(snapshotTasks))
            .Where(item => item.RequestedQuantity > 0)
            .ToList();
    }

    internal static void MergeIntoExistingPurchaseOrder(
        global::PurchaseOrder.Domain.Entities.PurchaseOrder purchaseOrder,
        IReadOnlyCollection<PurchaseOrderItemSnapshotDto> itemSnapshots,
        string? incomingNote,
        DateTime utcNow)
    {
        foreach (var snapshot in itemSnapshots)
        {
            var existingItem = purchaseOrder.Items.FirstOrDefault(item => item.ProductVariantId == snapshot.ProductVariantId);
            if (existingItem == null)
            {
                purchaseOrder.Items.Add(new PurchaseOrderItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = purchaseOrder.Id,
                    ProductVariantId = snapshot.ProductVariantId,
                    ProductName = snapshot.ProductName,
                    SKU = snapshot.SKU,
                    RequestedQuantity = snapshot.RequestedQuantity,
                    UnitPrice = snapshot.UnitPrice
                });

                continue;
            }

            existingItem.RequestedQuantity += snapshot.RequestedQuantity;
            existingItem.ProductName = snapshot.ProductName;
            existingItem.SKU = snapshot.SKU;
            existingItem.UnitPrice = snapshot.UnitPrice;
        }

        purchaseOrder.Note = MergeNotes(purchaseOrder.Note, incomingNote);
        purchaseOrder.TotalAmount = purchaseOrder.Items.Sum(item => item.RequestedQuantity * item.UnitPrice);
        purchaseOrder.UpdatedAt = utcNow;
    }

    internal static void ReplacePurchaseOrderItems(
        global::PurchaseOrder.Domain.Entities.PurchaseOrder purchaseOrder,
        IReadOnlyCollection<PurchaseOrderItemSnapshotDto> itemSnapshots,
        string? note,
        DateTime utcNow)
    {
        var snapshotMap = itemSnapshots.ToDictionary(item => item.ProductVariantId);
        var itemsToRemove = purchaseOrder.Items
            .Where(item => !snapshotMap.ContainsKey(item.ProductVariantId))
            .ToList();

        foreach (var item in itemsToRemove)
        {
            purchaseOrder.Items.Remove(item);
        }

        foreach (var snapshot in itemSnapshots)
        {
            var existingItem = purchaseOrder.Items.FirstOrDefault(item => item.ProductVariantId == snapshot.ProductVariantId);
            if (existingItem == null)
            {
                purchaseOrder.Items.Add(new PurchaseOrderItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseOrderId = purchaseOrder.Id,
                    ProductVariantId = snapshot.ProductVariantId,
                    ProductName = snapshot.ProductName,
                    SKU = snapshot.SKU,
                    RequestedQuantity = snapshot.RequestedQuantity,
                    UnitPrice = snapshot.UnitPrice
                });

                continue;
            }

            existingItem.ProductName = snapshot.ProductName;
            existingItem.SKU = snapshot.SKU;
            existingItem.RequestedQuantity = snapshot.RequestedQuantity;
            existingItem.UnitPrice = snapshot.UnitPrice;
        }

        if (purchaseOrder.Items.Count == 0)
            throw new ArgumentException("At least one item with quantity greater than 0 is required.");

        purchaseOrder.Note = note;
        purchaseOrder.TotalAmount = purchaseOrder.Items.Sum(item => item.RequestedQuantity * item.UnitPrice);
        purchaseOrder.UpdatedAt = utcNow;
    }

    private static void ValidateRequest(Guid storeId, IReadOnlyCollection<POItemCreateDto>? items, bool allowZeroQuantity)
    {
        if (storeId == Guid.Empty)
            throw new ArgumentException("StoreId is required.");

        if (items == null || items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        if (items.Any(item => item.ProductVariantId == Guid.Empty))
            throw new ArgumentException("ProductVariantId is required.");

        if (allowZeroQuantity)
        {
            if (items.Any(item => item.RequestedQuantity < 0))
                throw new ArgumentException("Requested quantity cannot be negative.");
        }
        else if (items.Any(item => item.RequestedQuantity <= 0))
        {
            throw new ArgumentException("Requested quantity must be greater than 0.");
        }
    }

    private static string MergeNotes(string? existingNote, string? incomingNote)
    {
        if (string.IsNullOrWhiteSpace(incomingNote))
            return existingNote ?? string.Empty;

        if (string.IsNullOrWhiteSpace(existingNote))
            return incomingNote.Trim();

        var trimmedIncoming = incomingNote.Trim();
        if (string.Equals(existingNote.Trim(), trimmedIncoming, StringComparison.Ordinal))
            return existingNote;

        return $"{existingNote.Trim()}{Environment.NewLine}{trimmedIncoming}";
    }
}
