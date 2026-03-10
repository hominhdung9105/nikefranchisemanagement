namespace Inventory.Application.DTOs
{
    public class StoreValidationResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class StoreCountResponse
    {
        public int Count { get; set; }
    }
}
