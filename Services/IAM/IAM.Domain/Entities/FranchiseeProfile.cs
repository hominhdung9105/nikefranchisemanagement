namespace IAM.Domain.Entities
{
    public class FranchiseeProfile
    {
        public Guid UserId { get; set; }

        // Cross-service reference to Franchise.Franchisees (no physical FK)
        public Guid FranchiseeId { get; set; }

        // Cross-service reference to Inventory.Stores (no physical FK)
        // Nullable: franchisee có thể chưa có store ngay khi tạo tài khoản
        public Guid? StoreId { get; set; }

        public string FullName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User User { get; set; } = null!;
    }
}
