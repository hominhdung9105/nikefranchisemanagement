namespace Inventory.Application.DTOs;

public class DeductStockRequest
{
    public List<DeductStockItemRequest> Items { get; set; } = new();
}

public class DeductStockItemRequest
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public byte[]? RowVersion { get; set; }
}
