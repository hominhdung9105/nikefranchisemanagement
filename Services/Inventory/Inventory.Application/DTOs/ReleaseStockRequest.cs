namespace Inventory.Application.DTOs;

public class ReleaseStockRequest
{
    public Guid OrderId { get; set; }
    public Guid StoreId { get; set; }
}
