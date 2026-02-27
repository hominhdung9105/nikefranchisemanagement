namespace Inventory.Application.DTOs;

public class ReserveStockRequest
{
    public Guid OrderId { get; set; }
    public Guid StoreId { get; set; }
    public Dictionary<Guid, int> Items { get; set; } = new();
}
