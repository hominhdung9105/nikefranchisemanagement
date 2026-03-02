namespace UserProfile.Application.Dtos
{
    public sealed class UserProfileDto
    {
        public Guid UserId { get; set; }
        public required string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string UserCategory { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
