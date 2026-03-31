using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using MediatR;
using Shared.Common;
using System;

namespace Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;

public class UpdateConstructionProgressCommand : IRequest<ApiResponse<ConstructionProgressResponse>>
{
    public Guid Id { get; set; }
    public Guid InspectorId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool AdvanceStoreStage { get; set; }

    public UpdateConstructionProgressCommand(Guid id, Guid inspectorId, UpdateConstructionProgressRequest dto)
    {
        Id = id;
        InspectorId = inspectorId;
        StageName = dto.StageName;
        Description = dto.Description;
        ImageUrl = dto.ImageUrl;
        AdvanceStoreStage = dto.AdvanceStoreStage;
    }
}
