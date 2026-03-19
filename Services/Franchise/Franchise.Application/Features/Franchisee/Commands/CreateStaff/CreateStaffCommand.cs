using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Commands.CreateStaff;

public class CreateStaffCommand : IRequest<ApiResponse<string>>
{
    public Guid FranchiseeId { get; set; }
    public CreateStaffRequest Dto { get; set; }

    public CreateStaffCommand(Guid franchiseeId, CreateStaffRequest dto)
    {
        FranchiseeId = franchiseeId;
        Dto = dto;
    }
}

public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, ApiResponse<string>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public CreateStaffCommandHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<string>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Role != "Manager" && request.Dto.Role != "Staff")
            return ApiResponse<string>.Fail("Role must be either 'Manager' or 'Staff'");

        var isOwner = await _integrationService.ValidateStoreOwnershipAsync(request.Dto.StoreId, request.FranchiseeId);
        if (!isOwner)
            return ApiResponse<string>.Fail("storeId does not belong to the current franchisee");

        var isOperational = await _integrationService.IsStoreOperationalAsync(request.Dto.StoreId);
        if (!isOperational)
            return ApiResponse<string>.Fail("Store is not Operational");

        var staffAccount = new CreateStaffAccountDto
        {
            FullName = request.Dto.FullName,
            Email = request.Dto.Email,
            Role = request.Dto.Role,
            StoreId = request.Dto.StoreId
        };

        var created = await _integrationService.CreateUserAccountAsync(staffAccount);
        if (!created)
            return ApiResponse<string>.Fail("Failed to create staff account");

        return ApiResponse<string>.Success("Staff account created successfully");
    }
}
