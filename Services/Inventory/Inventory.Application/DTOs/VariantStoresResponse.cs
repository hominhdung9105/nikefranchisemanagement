namespace Inventory.Application.DTOs;

public class VariantStoresResponse
{
    public Guid VariantId { get; set; }
    public List<VariantStoreDto> Stores { get; set; } = new();
}
