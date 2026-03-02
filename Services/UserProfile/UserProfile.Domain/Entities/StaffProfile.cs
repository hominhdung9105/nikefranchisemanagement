using UserProfile.Domain.Enums;

namespace UserProfile.Domain.Entities
{
    public class StaffProfile
    {
        public Guid UserId { get; set; }
        public Guid StoreId { get; set; }
        public StaffPosition Position { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        public Profile UserProfile { get; set; } = null!;
    }
}
