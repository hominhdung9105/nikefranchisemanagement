namespace Franchise.Application.Features.ConstructionProgress.Commands.Dtos;

public class UpdateConstructionProgressRequest
{
    public string StageName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool AdvanceStoreStage { get; set; }
}
