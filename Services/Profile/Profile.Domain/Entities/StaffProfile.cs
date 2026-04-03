using Profile.Domain.Enums;

namespace Profile.Domain.Entities;

public class StaffProfile
{
    public Guid UserId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? FranchiseeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; } = StaffPosition.Staff;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
