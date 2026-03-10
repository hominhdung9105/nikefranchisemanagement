namespace Inventory.Application.DTOs;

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
