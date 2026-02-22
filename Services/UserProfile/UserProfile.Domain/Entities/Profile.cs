using UserProfile.Domain.Enums;

namespace UserProfile.Domain.Entities
{
    public class Profile
    {
        public Guid UserId { get; set; }
        public required string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public UserCategory UserCategory { get; set; }
        public ProfileStatus Status { get; set; } = ProfileStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public StaffProfile? StaffProfile { get; set; }
        public CustomerProfile? CustomerProfile { get; set; }
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
