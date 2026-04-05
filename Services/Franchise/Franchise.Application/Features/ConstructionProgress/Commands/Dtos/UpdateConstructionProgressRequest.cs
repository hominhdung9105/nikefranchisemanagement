using Microsoft.AspNetCore.Http;

namespace Franchise.Application.Features.ConstructionProgress.Commands.Dtos;

public class UpdateConstructionProgressRequest
{
    public string StageName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
    public bool AdvanceStoreStage { get; set; }
}
