namespace Inventory.Application.DTOs;

public class CheckAvailabilityRequest
{
    public Guid StoreId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int RequiredQuantity { get; set; }
}
