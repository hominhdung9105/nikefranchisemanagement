using System;
using System.Collections.Generic;

namespace Inventory.Domain.Entities
{
    public class Store
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Cross-service reference to Franchise.Franchisees (no physical FK)
        public Guid FranchiseeId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Region { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        
        // Cross-service reference to IAM.Users (no physical FK)
        public Guid? ManagerUserId { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<StoreInventory> Inventories { get; set; } = new List<StoreInventory>();
        public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }
}
