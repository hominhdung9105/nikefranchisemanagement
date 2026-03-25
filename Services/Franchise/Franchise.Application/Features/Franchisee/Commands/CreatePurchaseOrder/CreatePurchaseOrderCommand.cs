//using Shared.Common;
//using Franchise.Application.Features.Common.Dtos;
//using Franchise.Application.Interface.Services;
//using MediatR;
//using Shared.Common.Exceptions;

//namespace Franchise.Application.Features.Franchisee.Commands.CreatePurchaseOrder;

//public class CreatePurchaseOrderCommand : IRequest<ApiResponse<CreatePurchaseOrderResponse>>
//{
//    public Guid FranchiseeId { get; set; }
//    public CreatePurchaseOrderRequest Dto { get; set; }

//    public CreatePurchaseOrderCommand(Guid franchiseeId, CreatePurchaseOrderRequest dto)
//    {
//        FranchiseeId = franchiseeId;
//        Dto          = dto;
//    }
//}

//public class CreatePurchaseOrderCommandHandler : IRequestHandler<CreatePurchaseOrderCommand, ApiResponse<CreatePurchaseOrderResponse>>
//{
//    public async Task<ApiResponse<CreatePurchaseOrderResponse>> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
//    {
//        if (request.Dto.Items == null || !request.Dto.Items.Any())
//            throw new ApiException(ResponseError.PurchaseOrderItemsEmpty);

//        foreach (var item in request.Dto.Items)
//        {
//            if (item.RequestedQuantity <= 0)
//                throw new ApiException(ResponseError.InvalidItemQuantity);
//        }

//        var poItems   = new List<POItemDto>();
//        decimal total = 0;

//        foreach (var item in request.Dto.Items)
//        {
//            var variantDetails = new { ProductName = "Nike Air Max Test", SKU = "NAM-TEST-001", CurrentPrice = 150.00m };
//            var poItem = new POItemDto
//            {
//                ProductVariantId  = item.ProductVariantId,
//                RequestedQuantity = item.RequestedQuantity,
//                ProductName       = variantDetails.ProductName,
//                SKU               = variantDetails.SKU,
//                UnitPrice         = variantDetails.CurrentPrice
//            };
//            poItems.Add(poItem);
//            total += variantDetails.CurrentPrice * item.RequestedQuantity;
//        }

//        var createdPO = new
//        {
//            Id          = Guid.NewGuid(),
//            Code        = "PO-" + DateTime.Now.ToString("yyMMdd-HHmm"),
//            TotalAmount = total,
//            Status      = "Submitted"
//        };

//        return ApiResponse<CreatePurchaseOrderResponse>.Success(new CreatePurchaseOrderResponse
//        {
//            Id          = createdPO.Id,
//            Code        = createdPO.Code,
//            TotalAmount = createdPO.TotalAmount,
//            Status      = createdPO.Status
//        }, "Purchase order created successfully");
//    }
//}
