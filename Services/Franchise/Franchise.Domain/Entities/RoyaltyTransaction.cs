namespace Franchise.Domain.Entities
{
    public class RoyaltyTransaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid FranchiseeId { get; set; }
        public Guid ContractId { get; set; }

        // Cross-service reference to Order.Orders (no physical FK)
        public Guid OrderId { get; set; }

        public decimal OrderAmount { get; set; }
        public decimal RoyaltyRate { get; set; }
        public decimal RoyaltyAmount { get; set; }
        public string Period { get; set; } = string.Empty; // e.g., "2026-03"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Franchisee Franchisee { get; set; } = null!;
        public FranchiseContract Contract { get; set; } = null!;
    }
}
