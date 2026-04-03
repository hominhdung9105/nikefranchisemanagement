namespace IAM.Application.Features.Common.Dtos.ProfileDtos;

public class ProfileSummaryDto
{
    public Guid UserId { get; set; }
    public string? FullName { get; set; }
    public string? PreferredRegion { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string? Position { get; set; }
}

public class StaffProfileDto
{
    public Guid UserId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
}

public class StoreMembershipCheckResponseDto
{
    public bool IsMember { get; set; }
}
