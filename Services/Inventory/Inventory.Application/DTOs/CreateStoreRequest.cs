using Inventory.Domain.Enums;

namespace Inventory.Application.DTOs
{
    public class CreateStoreRequest
    {
        // Cross-service references (no physical FK - trust the Admin caller)
        public Guid FranchiseeId { get; set; }
        public Guid ContractId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Region { get; set; }
        public decimal Area { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
