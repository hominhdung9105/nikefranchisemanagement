using Shared.Common.Dtos;

namespace Franchise.Application.Features.Common.Dtos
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

    public class StaffFilterDto : PaginationRequest
    {
        public Guid? StoreId { get; set; }
        public string? Role { get; set; } // Manager or Staff
    }

    public class ToggleStaffStatusResponse
    {
        public Guid UserId { get; set; }
        public string NewStatus { get; set; } = string.Empty;
    }
}
