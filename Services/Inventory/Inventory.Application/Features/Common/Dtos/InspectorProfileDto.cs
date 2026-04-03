namespace Inventory.Application.Features.Common.Dtos;

public class InspectorProfileDto
{
    public Guid UserId { get; set; }
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int MaxActiveStores { get; set; }
}
