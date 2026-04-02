using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Commands.CreateConstructionProgress
{
    public class CreateConstructionProgressCommand : IRequest<ApiResponse<ConstructionProgressResponse>>
    {
        public Guid InspectorId { get; }
        public CreateConstructionProgressRequest Dto { get; }

        public CreateConstructionProgressCommand(Guid inspectorId, CreateConstructionProgressRequest dto)
        {
            InspectorId = inspectorId;
            Dto = dto;
        }
    }

    public class CreateConstructionProgressCommandHandler : IRequestHandler<CreateConstructionProgressCommand, ApiResponse<ConstructionProgressResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFranchiseIntegrationService _integrationService;

        public CreateConstructionProgressCommandHandler(
            IUnitOfWork unitOfWork,
            IFranchiseIntegrationService integrationService)
        {
            _unitOfWork = unitOfWork;
            _integrationService = integrationService;
        }

        public async Task<ApiResponse<ConstructionProgressResponse>> Handle(CreateConstructionProgressCommand request, CancellationToken cancellationToken)
        {
            var isAssigned = await _integrationService.ValidateInspectorStoreAssignmentAsync(
                request.Dto.StoreId,
                request.InspectorId);

            if (!isAssigned)
                throw new ApiException(ResponseError.StoreNotAssignedToInspector);

            var progress = new Franchise.Domain.Entities.ConstructionProgress
            {
                Id = Guid.NewGuid(),
                StoreId = request.Dto.StoreId,
                StageName = request.Dto.StageName.Trim(),
                Description = request.Dto.Description?.Trim() ?? string.Empty,
                ImageUrl = request.Dto.ImageUrl?.Trim() ?? string.Empty,
                InspectorId = request.InspectorId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ConstructionProgress.AddAsync(progress);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (request.Dto.AdvanceStoreStage)
            {
                var advanced = await _integrationService.AdvanceStoreStageAsync(
                    request.Dto.StoreId,
                    request.InspectorId,
                    request.Dto.StageName);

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
    }
}
