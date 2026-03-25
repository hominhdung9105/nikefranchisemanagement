//using Shared.Common;
//using Franchise.Application.Features.Common.Dtos;
//using MediatR;
//using Shared.Common.Exceptions;
//using Shared.EventBus.Abstractions;
//using Shared.IntegrationEvents.Events.IAM;

//namespace Franchise.Application.Features.Franchisee.Commands.CreateStaff;

//public class CreateStaffCommand : IRequest<ApiResponse<string>>
//{
//    public Guid FranchiseeId { get; set; }
//    public Guid StoreId { get; set; }
//    public CreateStaffRequest Dto { get; set; }

//    public CreateStaffCommand(Guid franchiseeId, Guid storeId, CreateStaffRequest dto)
//    {
//        FranchiseeId = franchiseeId;
//        StoreId = storeId;
//        Dto          = dto;
//    }
//}

//public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, ApiResponse<string>>
//{
//    private readonly IEventBus _eventBus;

//    public CreateStaffCommandHandler(IEventBus eventBus)
//    {
//        _eventBus = eventBus;
//    }

//    public async Task<ApiResponse<string>> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
//    {
//        if (request.Dto.Role != "Manager" && request.Dto.Role != "Staff")
//            throw new ApiException(ResponseError.InvalidStaffRole);

//        if (request.StoreId == Guid.Empty)
//            throw new ApiException(ResponseError.FranchiseeStoreNotSynced);

//        await _eventBus.PublishAsync(new StaffAccountCreationRequestedIntegrationEvent
//        {
//            FranchiseeId = request.FranchiseeId,
//            StoreId      = request.StoreId,
//            FullName     = request.Dto.FullName,
//            Email        = request.Dto.Email,
//            Role         = request.Dto.Role
//        });

//        return ApiResponse<string>.Success(
//            "Staff account creation is being processed. The account will be ready shortly.");
//    }
//}
