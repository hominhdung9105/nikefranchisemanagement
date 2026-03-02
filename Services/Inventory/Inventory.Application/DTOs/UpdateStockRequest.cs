namespace Inventory.Application.DTOs;

public class UpdateStockRequest
{
    public int Quantity { get; set; }
    public string? Note { get; set; }
}
