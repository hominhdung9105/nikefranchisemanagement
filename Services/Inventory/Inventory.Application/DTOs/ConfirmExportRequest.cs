namespace Inventory.Application.DTOs;

public class ConfirmExportRequest
{
    public Guid OrderId { get; set; }
    public Guid StoreId { get; set; }
}
