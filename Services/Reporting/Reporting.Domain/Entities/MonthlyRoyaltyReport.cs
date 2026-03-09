namespace Reporting.Domain.Entities
{
    public class MonthlyRoyaltyReport
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Cross-service reference to Franchise.Franchisees (no physical FK)
        public Guid FranchiseeId { get; set; }

        public string Period { get; set; } = string.Empty; // e.g., "2026-03"
        public int TotalOrders { get; set; }
        public decimal GrossRevenue { get; set; }
        public decimal TotalRoyaltyFee { get; set; }
        public decimal NetRevenue { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}
