using Shared.Common.Dtos;

namespace Inventory.Application.Features.Common.Dtos;

public class PosProductSearchRequest : PaginationRequest
{
    public string? Keyword { get; set; }
}

public class PosProductVariantListItemDto
{
    public Guid VariantId { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class PosProductGroupDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Image { get; set; }
    public List<PosProductVariantListItemDto> Variants { get; set; } = new();
}

public class PosProductDetailDto
{
    public Guid VariantId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Image { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int LowStockThreshold { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
