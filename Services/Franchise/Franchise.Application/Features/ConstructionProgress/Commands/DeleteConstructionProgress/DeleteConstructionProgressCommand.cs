using MediatR;
using Shared.Common;
using System;

namespace Franchise.Application.Features.ConstructionProgress.Commands.DeleteConstructionProgress;

public class DeleteConstructionProgressCommand : IRequest<ApiResponse<bool>>
{
    public Guid Id { get; }
    public Guid InspectorId { get; }

    public DeleteConstructionProgressCommand(Guid id, Guid inspectorId)
    {
        Id = id;
        InspectorId = inspectorId;
    }
}
