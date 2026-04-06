namespace Inventory.Application.Features.Common.Dtos;

public class FranchiseeStoreInventoryVariantDto
{
    public Guid Id { get; set; }
    public Guid VariantId { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int LowStockThreshold { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class FranchiseeStoreInventoryProductDto
{
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Image { get; set; }
    public List<FranchiseeStoreInventoryVariantDto> Variants { get; set; } = new();
}

public class StoreInventoryProductsResponse
{
    public Guid StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public List<FranchiseeStoreInventoryProductDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}

public class ProductVariantDetailsDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public bool IsActive { get; set; }
    public bool IsLimitedEdition { get; set; }
    public string? ProductName { get; set; }
    public List<VariantStoreDto> Stores { get; set; } = new();
}

public class ProductVariantInventoryMetadataDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();
}

public class ProductDetailsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Technology { get; set; }
    public int Gender { get; set; }
    public decimal BasePrice { get; set; }
    public int Status { get; set; }
    public List<ProductCategoryDto> Categories { get; set; } = new();
    public List<ProductImageDto> Images { get; set; } = new();
}

public class ProductCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public List<ProductCategoryDto> SubCategories { get; set; } = new();
}

public class ProductImageDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMain { get; set; }
    public int SortOrder { get; set; }
}
