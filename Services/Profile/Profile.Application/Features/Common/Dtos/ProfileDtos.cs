using Profile.Domain.Enums;

namespace Profile.Application.Features.Common.Dtos;

public class ProfileSummaryDto
{
    public Guid UserId { get; set; }
    public string? FullName { get; set; }
    public string? PreferredRegion { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string? Position { get; set; }
}

public class ProfileSummaryBatchRequestDto
{
    public List<Guid> UserIds { get; set; } = new();
}

public class StaffProfileCreateRequestDto
{
    public Guid UserId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = StaffPosition.Staff.ToString();
}

public class StaffProfileUpdateRequestDto
{
    public string? FullName { get; set; }
    public Guid? StoreId { get; set; }
    public string? Position { get; set; }
}

public class StaffProfileSearchRequestDto
{
    public List<Guid>? StoreIds { get; set; }
    public Guid? FranchiseeId { get; set; }
}

public class StaffProfileResponseDto
{
    public Guid UserId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
}

public class FranchiseeProfileUpsertRequestDto
{
    public Guid UserId { get; set; }
    public Guid FranchiseeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
}

public class FranchiseeStoreLinkRequestDto
{
    public Guid StoreId { get; set; }
}

public class StoreMembershipCheckRequestDto
{
    public Guid UserId { get; set; }
    public Guid StoreId { get; set; }
}

public class StoreMembershipCheckResponseDto
{
    public bool IsMember { get; set; }
}

public class InspectorProfileResponseDto
{
    public Guid UserId { get; set; }
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int MaxActiveStores { get; set; }
}

public class ConsultantProfileResponseDto
{
    public Guid UserId { get; set; }
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int MaxActiveApplications { get; set; }
}
