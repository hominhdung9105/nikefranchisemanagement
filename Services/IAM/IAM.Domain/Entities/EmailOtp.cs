using IAM.Domain.Enums;

namespace IAM.Domain.Entities
{
    public class EmailOtp
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string Email { get; set; } = null!;
        public EmailOtpPurpose Purpose { get; set; }
        public string CodeHash { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UsedAt { get; set; }
        public DateTime? InvalidatedAt { get; set; }

        public User? User { get; set; }
    }
}
