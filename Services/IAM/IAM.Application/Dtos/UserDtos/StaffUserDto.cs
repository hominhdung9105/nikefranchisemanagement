namespace IAM.Application.Dtos.UserDtos
{
    public class StaffUserRequestDto
    {
        public List<Guid>? StoreIds { get; set; }
        public string? Role { get; set; }
    }

    public class CreateStaffRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public Guid FranchiseeId { get; set; }

        /// <summary>VD: "Staff", "Manager"</summary>
        public string Position { get; set; } = "Staff";

        /// <summary>RoleIds để gán quyền ngay khi tạo</summary>
        public List<Guid> RoleIds { get; set; } = new();
    }

    public class StaffUserResponseDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public Guid? FranchiseeId { get; set; }
        public string Position { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
