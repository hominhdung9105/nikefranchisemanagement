namespace IAM.Application.Features.Common.Dtos.UserDtos
{
    public class PaginationRequestDto
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class StaffUserRequestDto : PaginationRequestDto
    {
        public List<Guid>? StoreIds { get; set; }
        public string? Role { get; set; }
    }

    public class UpdateStaffRequestDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public Guid? StoreId { get; set; }
        public string? Role { get; set; }
    }

    public class CreateStaffRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Guid? StoreId { get; set; }
        public Guid FranchiseeId { get; set; }

        public string Position { get; set; } = "Staff";

        /// <summary>Role để gán quyền ngay khi tạo</summary>
        public string Role { get; set; } = "Staff";
    }

    public class StaffUserResponseDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public Guid? FranchiseeId { get; set; }
        public string Position { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
