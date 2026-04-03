namespace Franchise.Application.Features.Common.Dtos;

public class ConsultantProfileDto
{
    public Guid UserId { get; set; }
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int MaxActiveApplications { get; set; }
}
