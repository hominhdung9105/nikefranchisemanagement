using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Inventory.Commands.AddStock;

public record AddStockCommand(Guid StoreId, AddStockRequest Request, Guid UserId)
    : IRequest<ApiResponse<string>>;

public class AddStockCommandHandler : IRequestHandler<AddStockCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddStockCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(AddStockCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        if (req.Items == null || req.Items.Count == 0)
            throw new ApiException(ResponseError.StockItemsEmpty);

        if (req.Items.Any(i => i.Quantity <= 0))
            throw new ApiException(ResponseError.StockItemQuantityInvalid);

        _ = await _unitOfWork.Stores.GetByIdAsync(command.StoreId)
            ?? throw new ApiException(ResponseError.StoreNotFound);

        var referenceType = string.IsNullOrWhiteSpace(req.ReferenceType)
            ? "PURCHASE_ORDER"
            : req.ReferenceType.Trim();

        if (req.ReferenceId.HasValue)
        {
            var existingTransactions = await _unitOfWork.InventoryTransactions
                .GetTransactionsByReferenceAsync(referenceType, req.ReferenceId.Value);

            if (existingTransactions.Count > 0)
                return ApiResponse<string>.Success("Stock addition already applied.");
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            foreach (var item in req.Items)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(command.StoreId, item.ProductVariantId);

                if (inventory == null)
                {
                    inventory = new StoreInventory
                    {
                        StoreId           = command.StoreId,
                        ProductVariantId  = item.ProductVariantId,
                        Quantity          = item.Quantity,
                        LowStockThreshold = 5,
                        UpdatedAt         = DateTime.UtcNow
                    };
                    await _unitOfWork.StoreInventories.AddAsync(inventory);
                }
                else
                {
                    inventory.Quantity  += item.Quantity;
                    inventory.UpdatedAt  = DateTime.UtcNow;
                    await _unitOfWork.StoreInventories.UpdateAsync(inventory);
                }

                await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    StoreId          = command.StoreId,
                    ProductVariantId = item.ProductVariantId,
                    TransactionType  = InventoryTransactionType.IN,
                    Quantity         = item.Quantity,
                    ReferenceType    = referenceType,
                    ReferenceId      = req.ReferenceId,
                    CreatedBy        = command.UserId,
                    Note             = "Stock added from inbound flow"
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
            return ApiResponse<string>.Success("Stock added successfully");
        }
        catch (ApiException)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw new ApiException(ResponseError.InternalError);
        }
    }
}
