using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;

public class UpdateConstructionProgressCommandHandler : IRequestHandler<UpdateConstructionProgressCommand, ApiResponse<ConstructionProgressResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFranchiseIntegrationService _integrationService;
    private readonly IImageStorageService _imageStorageService;

    public UpdateConstructionProgressCommandHandler(
        IUnitOfWork unitOfWork,
        IFranchiseIntegrationService integrationService,
        IImageStorageService imageStorageService)
    {
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
        _imageStorageService = imageStorageService;
    }

    public async Task<ApiResponse<ConstructionProgressResponse>> Handle(UpdateConstructionProgressCommand request, CancellationToken cancellationToken)
    {
        var progress = await _unitOfWork.ConstructionProgress.GetByIdAsync(request.Id);

        if (progress == null)
            throw new ApiException(ResponseError.ConstructionProgressNotFound);

        if (progress.InspectorId != request.InspectorId)
            throw new ApiException(ResponseError.Unauthorized);

        var isAssigned = await _integrationService.ValidateInspectorStoreAssignmentAsync(
            progress.StoreId,
            request.InspectorId);

        if (!isAssigned)
            throw new ApiException(ResponseError.StoreNotAssignedToInspector);

        progress.StageName = request.StageName.Trim();
        progress.Description = request.Description?.Trim();

        if (request.Image is { Length: > 0 })
        {
            ValidateImage(request.Image);
            await using var stream = request.Image.OpenReadStream();
            var fileName = $"construction_progress_{progress.StoreId}_{Guid.NewGuid():N}{Path.GetExtension(request.Image.FileName)}";
            progress.ImageUrl = await _imageStorageService.UploadImageAsync(stream, fileName, request.Image.ContentType, cancellationToken);
        }

        await _unitOfWork.ConstructionProgress.UpdateAsync(progress);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (request.AdvanceStoreStage)
        {
            var advanced = await _integrationService.AdvanceStoreStageAsync(
                progress.StoreId,
                request.InspectorId,
                request.StageName);

            if (!advanced)
                throw new ApiException(ResponseError.InvalidStoreStatusTransition);
        }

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

    private static void ValidateImage(IFormFile file)
    {
        if (file.ContentType == null || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new ApiException(ResponseError.OnlyImageAllowed);
    }
}
