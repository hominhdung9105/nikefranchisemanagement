namespace IAM.Application.Dtos.UserDtos
{
    public class StaffUserRequestDto
    {
        public List<Guid>? StoreIds { get; set; }
        public string? Role { get; set; }
    }

    public class StaffUserResponseDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public string Position { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
