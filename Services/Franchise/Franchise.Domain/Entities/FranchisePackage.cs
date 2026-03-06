namespace Franchise.Domain.Entities
{
    public class FranchisePackage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public decimal MinArea { get; set; }        // m²
        public decimal MinCapital { get; set; }     // VND
        public decimal FranchiseFee { get; set; }   // VND one-time
        public decimal RoyaltyRate { get; set; }    // default %, e.g. 8.0

        public int ContractDurationMonths { get; set; }

        // JSON array of allowed regions, e.g. ["South","Central","North"]
        public string AllowedRegions { get; set; } = "[]";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<PackageSelection> PackageSelections { get; set; } = new List<PackageSelection>();
    }
}
