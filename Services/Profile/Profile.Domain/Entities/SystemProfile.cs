namespace Profile.Domain.Entities;

public class SystemProfile
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PreferredRegion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
