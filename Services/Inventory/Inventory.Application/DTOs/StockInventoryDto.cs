namespace Inventory.Application.DTOs;

public class StockInventoryDto
{
    public Guid Id { get; set; }
    public Guid StoreId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public DateTime UpdatedAt { get; set; }
}
