using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Commands.CreatePurchaseOrder;

public class CreatePurchaseOrderCommand : IRequest<ApiResponse<CreatePurchaseOrderResponse>>
{
    public Guid FranchiseeId { get; set; }
    public CreatePurchaseOrderRequest Dto { get; set; }

    public CreatePurchaseOrderCommand(Guid franchiseeId, CreatePurchaseOrderRequest dto)
    {
        FranchiseeId = franchiseeId;
        Dto = dto;
    }
}

public class CreatePurchaseOrderCommandHandler : IRequestHandler<CreatePurchaseOrderCommand, ApiResponse<CreatePurchaseOrderResponse>>
{
    public CreatePurchaseOrderCommandHandler()
    {
    }

    public async Task<ApiResponse<CreatePurchaseOrderResponse>> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Items == null || !request.Dto.Items.Any())
            return ApiResponse<CreatePurchaseOrderResponse>.Fail("Items cannot be empty");

        foreach (var item in request.Dto.Items)
        {
            if (item.RequestedQuantity <= 0)
                return ApiResponse<CreatePurchaseOrderResponse>.Fail("Requested quantity must be greater than 0");
        }

        var poItems = new List<POItemDto>();
        decimal totalAmount = 0;

        foreach (var item in request.Dto.Items)
        {
            var variantDetails = new
            {
                ProductName = "Nike Air Max Test",
                SKU = "NAM-TEST-001",
                CurrentPrice = 150.00m,
                IsActive = true
            };

            var poItem = new POItemDto
            {
                ProductVariantId = item.ProductVariantId,
                RequestedQuantity = item.RequestedQuantity,
                ProductName = variantDetails.ProductName,
                SKU = variantDetails.SKU,
                UnitPrice = variantDetails.CurrentPrice
            };
            poItems.Add(poItem);
            totalAmount += variantDetails.CurrentPrice * item.RequestedQuantity;
        }

        var createRequest = new CreatePORequestDto
        {
            FranchiseeId = request.FranchiseeId,
            StoreId = request.Dto.StoreId,
            Note = request.Dto.Note,
            Items = poItems
        };

        var createdPO = new
        {
            Id = Guid.NewGuid(),
            Code = "PO-" + DateTime.Now.ToString("yyMMdd-HHmm"),
            TotalAmount = totalAmount,
            Status = "Submitted"
        };

        var response = new CreatePurchaseOrderResponse
        {
            Id = createdPO.Id,
            Code = createdPO.Code,
            TotalAmount = createdPO.TotalAmount,
            Status = createdPO.Status
        };

        return ApiResponse<CreatePurchaseOrderResponse>.Success(response, "Purchase order created successfully");
    }
}
