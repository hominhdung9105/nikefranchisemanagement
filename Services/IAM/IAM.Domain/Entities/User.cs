using IAM.Domain.Enums;

namespace IAM.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsEmailVerified { get; set; }
        public DateTime? EmailVerifiedAt { get; set; }

        public UserStatus Status { get; set; } = UserStatus.Active;

        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutEnd { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<EmailOtp> EmailOtps { get; set; } = new List<EmailOtp>();
        public FranchiseeProfile? FranchiseeProfile { get; set; }
        public StaffProfile? StaffProfile { get; set; }
        public SystemProfile? SystemProfile { get; set; }
    }
}
