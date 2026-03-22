using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using MediatR;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.IAM;

namespace Franchise.Application.Features.Franchisee.Commands.CreateStaff;

public class CreateStaffCommand : IRequest<ApiResponse<string>>
{
    public Guid FranchiseeId { get; set; }
    public CreateStaffRequest Dto { get; set; }

    public CreateStaffCommand(Guid franchiseeId, CreateStaffRequest dto)
    {
        FranchiseeId = franchiseeId;
        Dto          = dto;
    }
}

public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, ApiResponse<string>>
{
    private readonly IEventBus _eventBus;

    public CreateStaffCommandHandler(IEventBus eventBus)
        => _eventBus = eventBus;

    public async Task<ApiResponse<string>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Role != "Manager" && request.Dto.Role != "Staff")
            throw new ApiException(ResponseError.InvalidStaffRole);

        // Publish event → IAM service sẽ tự tạo user account bất đồng bộ
        // Không gọi HTTP nữa → không bị block, không depend vào Inventory validation
        await _eventBus.PublishAsync(new StaffAccountCreationRequestedIntegrationEvent
        {
            FranchiseeId = request.FranchiseeId,
            StoreId      = request.Dto.StoreId,
            FullName     = request.Dto.FullName,
            Email        = request.Dto.Email,
            Role         = request.Dto.Role
        });

        return ApiResponse<string>.Success(
            "Staff account creation is being processed. The account will be ready shortly.");
    }
}
