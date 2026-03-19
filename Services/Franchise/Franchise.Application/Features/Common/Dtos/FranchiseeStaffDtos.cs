namespace Franchise.Application.Features.Common.Dtos;
{
    public class FranchiseeStaffResponse
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Active or Inactive
    }

    public class StaffFilterDto
    {
        public Guid? StoreId { get; set; }
        public string? Role { get; set; } // Manager or Staff
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class ToggleStaffStatusResponse
    {
        public Guid UserId { get; set; }
        public string NewStatus { get; set; } = string.Empty;
    }
}
