namespace Profile.Domain.Entities;

public class ConsultantProfile
{
    public Guid UserId { get; set; }
    public string Region { get; set; } = string.Empty;
    public int MaxActiveApplications { get; set; } = 5;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
