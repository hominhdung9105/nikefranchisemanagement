using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Inventory.Application.Features.Inventory.Commands.UpdateInventory;

public record UpdateInventoryCommand(Guid StoreId, Guid ProductVariantId, UpdateStockRequest Request, Guid UserId)
    : IRequest<ApiResponse<string>>;

public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand, ApiResponse<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInventoryCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> Handle(UpdateInventoryCommand command, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var inventory = await _unitOfWork.StoreInventories
                .GetByStoreAndProductVariantAsync(command.StoreId, command.ProductVariantId);

            if (inventory == null)
            {
                inventory = new StoreInventory
                {
                    StoreId          = command.StoreId,
                    ProductVariantId = command.ProductVariantId,
                    Quantity         = command.Request.Quantity,
                    LowStockThreshold = 10
                };
                await _unitOfWork.StoreInventories.AddAsync(inventory);

                await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                {
                    StoreId          = command.StoreId,
                    ProductVariantId = command.ProductVariantId,
                    TransactionType  = InventoryTransactionType.IN,
                    Quantity         = command.Request.Quantity,
                    ReferenceType    = "MANUAL",
                    CreatedBy        = command.UserId,
                    Note             = command.Request.Note ?? "Initial stock setup"
                });
            }
            else
            {
                var diff = command.Request.Quantity - inventory.Quantity;
                inventory.Quantity  = command.Request.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.StoreInventories.UpdateAsync(inventory);

                if (diff != 0)
                    await _unitOfWork.InventoryTransactions.AddAsync(new InventoryTransaction
                    {
                        StoreId          = command.StoreId,
                        ProductVariantId = command.ProductVariantId,
                        TransactionType  = diff > 0 ? InventoryTransactionType.IN : InventoryTransactionType.OUT,
                        Quantity         = Math.Abs(diff),
                        ReferenceType    = "MANUAL",
                        CreatedBy        = command.UserId,
                        Note             = command.Request.Note ?? "Manual stock adjustment"
                    });
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
            return ApiResponse<string>.Success("Stock updated successfully");
        }
        catch (ApiException)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw new ApiException(ResponseError.InternalError);
        }
    }
}
