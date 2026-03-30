using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;

public class UpdateConstructionProgressCommandHandler : IRequestHandler<UpdateConstructionProgressCommand, ApiResponse<ConstructionProgressResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateConstructionProgressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ConstructionProgressResponse>> Handle(UpdateConstructionProgressCommand request, CancellationToken cancellationToken)
    {
        var progress = await _unitOfWork.ConstructionProgress.GetByIdAsync(request.Id);
        
        if (progress == null)
            throw new ApiException(ResponseError.ConstructionProgressNotFound);

        if (progress.InspectorId != request.InspectorId)
            throw new ApiException(ResponseError.Unauthorized);

        progress.StageName = request.StageName.Trim();
        progress.Description = request.Description?.Trim();
        progress.ImageUrl = request.ImageUrl?.Trim();

        await _unitOfWork.ConstructionProgress.UpdateAsync(progress);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new ConstructionProgressResponse
        {
            Id = progress.Id,
            StoreId = progress.StoreId,
            StageName = progress.StageName,
            Description = progress.Description,
            ImageUrl = progress.ImageUrl,
            InspectorId = progress.InspectorId,
            CreatedAt = progress.CreatedAt
        };

        return ApiResponse<ConstructionProgressResponse>.Success(response);
    }
}
