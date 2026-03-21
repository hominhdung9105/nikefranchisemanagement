using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Exceptions;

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
    private readonly IFranchiseIntegrationService _integrationService;

    public CreateStaffCommandHandler(IFranchiseIntegrationService integrationService)
        => _integrationService = integrationService;

    public async Task<ApiResponse<string>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Role != "Manager" && request.Dto.Role != "Staff")
            throw new ApiException(ResponseError.InvalidStaffRole);

        var isOwner = await _integrationService.ValidateStoreOwnershipAsync(request.Dto.StoreId, request.FranchiseeId);
        if (!isOwner)
            throw new ApiException(ResponseError.StoreNotBelongToFranchisee);

        var isOperational = await _integrationService.IsStoreOperationalAsync(request.Dto.StoreId);
        if (!isOperational)
            throw new ApiException(ResponseError.FranchiseeNotActive);

        var staffAccount = new CreateStaffAccountDto
        {
            FullName = request.Dto.FullName,
            Email    = request.Dto.Email,
            Role     = request.Dto.Role,
            StoreId  = request.Dto.StoreId
        };

        var created = await _integrationService.CreateUserAccountAsync(staffAccount);
        if (!created)
            throw new ApiException(ResponseError.StaffCreationFailed);

        return ApiResponse<string>.Success("Staff account created successfully");
    }
}
