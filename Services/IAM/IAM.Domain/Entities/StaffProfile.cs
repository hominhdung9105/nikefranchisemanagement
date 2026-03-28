using IAM.Domain.Enums;

namespace IAM.Domain.Entities
{
    public class StaffProfile
    {
        public Guid UserId { get; set; }

        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }
        public string FullName { get; set; } = string.Empty;

        public StaffPosition Position { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        // Cross-service reference to IAM.Users - Franchisee who created this account
        public Guid? AssignedBy { get; set; }

        // Navigation property
        public User User { get; set; } = null!;
    }
}
