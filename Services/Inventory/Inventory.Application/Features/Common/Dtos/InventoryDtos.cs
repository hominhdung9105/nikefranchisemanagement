using Shared.Common.Dtos;

namespace Inventory.Application.Features.Common.Dtos;

public class StockInventoryDto
{
    public Guid Id { get; set; }
    public Guid StoreId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public int LowStockThreshold { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class LowStockProductDto
{
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int LowStockThreshold { get; set; }
}

public class InventorySearchRequest : PaginationRequest
{
    public string? SearchTerm { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public bool? IsLowStock { get; set; }
    public int LowStockThreshold { get; set; } = 10;
}

public class UpdateStockRequest
{
    public int Quantity { get; set; }
    public string? Note { get; set; }
}

public class DeductStockRequest
{
    public Guid? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    public List<DeductStockItemRequest> Items { get; set; } = new();
}

public class DeductStockItemRequest
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class AddStockRequest
{
    public Guid? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
    public List<AddStockItemRequest> Items { get; set; } = new();
}

public class AddStockItemRequest
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
}

public class CheckAvailabilityRequest
{
    public Guid StoreId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int RequiredQuantity { get; set; }
}

public class CheckAvailabilityResponse
{
    public bool Available { get; set; }
    public int AvailableQuantity { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class VariantStoresResponse
{
    public Guid VariantId { get; set; }
    public List<VariantStoreDto> Stores { get; set; } = new();
}

public class VariantStoreDto
{
    public Guid StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
}
