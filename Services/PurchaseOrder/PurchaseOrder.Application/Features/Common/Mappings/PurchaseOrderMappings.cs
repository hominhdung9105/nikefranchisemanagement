using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Domain.Entities;
using PurchaseOrder.Domain.Enums;
using PurchaseOrder.Application.Common.Interfaces.Services;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Application.Features.Common.Mappings;

internal static class PurchaseOrderMappings
{
    public static PurchaseOrderDto ToDto(this POEntity entity)
    {
        return new PurchaseOrderDto
        {
            Id = entity.Id,
            Code = entity.Code,
            FranchiseeId = entity.FranchiseeId,
            StoreId = entity.StoreId,
            StoreName = string.Empty,
            Status = entity.Status,
            TotalAmount = entity.TotalAmount,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            EditableUntil = entity.CreatedAt.Add(PurchaseOrderRules.EditableWindow),
            IsEditable = PurchaseOrderRules.CanEdit(entity, DateTime.UtcNow),
            Note = entity.Note,
            ApprovedBy = entity.ApprovedBy,
            ApprovedAt = entity.ApprovedAt,
            ShippedAt = entity.ShippedAt,
            DeliveredAt = entity.DeliveredAt,
            RejectReason = entity.RejectReason ?? string.Empty,
            CancelReason = entity.CancelReason,
            Items = entity.Items.Select(i => new PurchaseOrderItemDto
            {
                Id = i.Id,
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductName,
                SKU = i.SKU,
                RequestedQuantity = i.RequestedQuantity,
                ApprovedQuantity = i.ApprovedQuantity,
                ReceivedQuantity = i.ReceivedQuantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.RequestedQuantity * i.UnitPrice
            }).ToList()
        };
    }

    public static async Task<PurchaseOrderDto> ToDtoAsync(
        this POEntity entity,
        IInventoryIntegrationService inventoryIntegrationService,
        CancellationToken cancellationToken = default)
    {
        var dto = entity.ToDto();
        var store = await inventoryIntegrationService.GetStoreByIdAsync(entity.StoreId, cancellationToken);
        dto.StoreName = store?.Name ?? string.Empty;
        return dto;
    }

    public static async Task<List<PurchaseOrderDto>> ToDtosAsync(
        this IEnumerable<POEntity> entities,
        IInventoryIntegrationService inventoryIntegrationService,
        CancellationToken cancellationToken = default)
    {
        var purchaseOrders = entities.ToList();
        if (purchaseOrders.Count == 0)
            return new List<PurchaseOrderDto>();

        var distinctStoreIds = purchaseOrders
            .Select(entity => entity.StoreId)
            .Distinct()
            .ToList();

        var storeTasks = distinctStoreIds.ToDictionary(
            storeId => storeId,
            storeId => inventoryIntegrationService.GetStoreByIdAsync(storeId, cancellationToken));

        await Task.WhenAll(storeTasks.Values);

        var storeNamesById = storeTasks.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.Result?.Name ?? string.Empty);

        return purchaseOrders.Select(entity =>
        {
            var dto = entity.ToDto();
            dto.StoreName = storeNamesById.GetValueOrDefault(entity.StoreId, string.Empty);
            return dto;
        }).ToList();
    }

    public static POEntity CreateSubmittedOrder(CreatePurchaseOrderRequest request, Guid franchiseeId, Guid storeId)
    {
        return CreateOrder(
            request.Note,
            request.Items.Select(i => new PurchaseOrderItemSnapshotDto
            {
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductName,
                SKU = i.SKU,
                RequestedQuantity = i.RequestedQuantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            franchiseeId,
            storeId,
            PurchaseOrderStatus.Submitted);
    }

    public static POEntity CreateSubmittedOrder(
        string? note,
        IReadOnlyCollection<PurchaseOrderItemSnapshotDto> items,
        Guid franchiseeId,
        Guid storeId)
    {
        return CreateOrder(note, items, franchiseeId, storeId, PurchaseOrderStatus.Submitted);
    }

    public static POEntity CreatePendingFranchiseeApprovalOrder(
        string? note,
        IReadOnlyCollection<PurchaseOrderItemSnapshotDto> items,
        Guid franchiseeId,
        Guid storeId)
    {
        return CreateOrder(note, items, franchiseeId, storeId, PurchaseOrderStatus.PendingFranchiseeApproval);
    }

    private static POEntity CreateOrder(
        string? note,
        IReadOnlyCollection<PurchaseOrderItemSnapshotDto> items,
        Guid franchiseeId,
        Guid storeId,
        PurchaseOrderStatus status)
    {
        var purchaseOrderId = Guid.NewGuid();

        return new POEntity
        {
            Id = purchaseOrderId,
            Code = GeneratePOCode(status),
            FranchiseeId = franchiseeId,
            StoreId = storeId,
            Status = status,
            TotalAmount = items.Sum(i => i.RequestedQuantity * i.UnitPrice),
            CreatedAt = DateTime.UtcNow,
            Note = note,
            Items = items.Select(i => new PurchaseOrderItem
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
    }

    private static string GeneratePOCode(PurchaseOrderStatus status)
    {
        var prefix = status == PurchaseOrderStatus.PendingFranchiseeApproval ? "MPO" : "PO";
        var timestamp = DateTime.UtcNow;
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        return $"{prefix}-{timestamp:yyMMdd-HHmmssfff}-{suffix}";
    }
}
