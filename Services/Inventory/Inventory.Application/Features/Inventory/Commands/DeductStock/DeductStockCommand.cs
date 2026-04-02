using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Inventory.Commands.DeductStock;

public record DeductStockCommand(Guid StoreId, DeductStockRequest Request, Guid UserId)
    : IRequest<ApiResponse<string>>;

public class DeductStockCommandHandler : IRequestHandler<DeductStockCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeductStockCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(DeductStockCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        if (req.Items == null || req.Items.Count == 0)
            throw new ApiException(ResponseError.StockItemsEmpty);

        if (req.Items.Any(i => i.Quantity <= 0))
            throw new ApiException(ResponseError.StockItemQuantityInvalid);

        _ = await _unitOfWork.Stores.GetByIdAsync(command.StoreId)
            ?? throw new ApiException(ResponseError.StoreNotFound);

        var referenceType = string.IsNullOrWhiteSpace(req.ReferenceType)
            ? "ORDER"
            : req.ReferenceType.Trim();

        if (req.ReferenceId.HasValue)
        {
            var existingTransactions = await _unitOfWork.InventoryTransactions
                .GetTransactionsByReferenceAsync(referenceType, req.ReferenceId.Value);

            if (existingTransactions.Count > 0)
                return ApiResponse<string>.Success("Stock deduction already applied.");
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            foreach (var item in req.Items)
            {
                var inventory = await _unitOfWork.StoreInventories
                    .GetByStoreAndProductVariantAsync(command.StoreId, item.ProductVariantId)
                    ?? throw new ApiException(ResponseError.InventoryVariantNotFound);

                if (item.RowVersion is { Length: > 0 } && !inventory.RowVersion.SequenceEqual(item.RowVersion))
                    throw new ApiException(ResponseError.StockVersionConflict);

                if (inventory.Quantity < item.Quantity)
                    throw new ApiException(ResponseError.InsufficientStock);

                inventory.Quantity  -= item.Quantity;
                inventory.UpdatedAt  = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    StoreId          = command.StoreId,
                    ProductVariantId = item.ProductVariantId,
                    TransactionType  = InventoryTransactionType.OUT,
                    Quantity         = item.Quantity,
                    ReferenceType    = referenceType,
                    ReferenceId      = req.ReferenceId,
                    CreatedBy        = command.UserId,
                    Note             = "Stock deducted by POS order"
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
            return ApiResponse<string>.Success("Stock deducted successfully");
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
