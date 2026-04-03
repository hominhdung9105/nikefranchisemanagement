namespace Profile.Domain.Entities;

public class FranchiseeProfile
{
    public Guid UserId { get; set; }
    public Guid FranchiseeId { get; set; }
    public Guid? StoreId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? NationalId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
