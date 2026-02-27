namespace Inventory.Application.DTOs;

public class CheckAvailabilityResponse
{
    public bool Available { get; set; }
    public int AvailableQuantity { get; set; }
    public string Message { get; set; } = string.Empty;
}
