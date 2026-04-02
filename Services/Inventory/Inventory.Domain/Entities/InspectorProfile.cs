using System;

namespace Inventory.Domain.Entities
{
    public class InspectorProfile
    {
        public Guid UserId { get; set; }
        public string Region { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int MaxActiveStores { get; set; } = 5;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
