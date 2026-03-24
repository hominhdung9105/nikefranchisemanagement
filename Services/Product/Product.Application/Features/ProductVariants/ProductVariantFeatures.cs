using MediatR;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Shared.Common.Dtos;

namespace Product.Application.Features.ProductVariants;

public record GetProductVariantByIdQuery(Guid Id) : IRequest<ProductVariantResponse?>;
public record GetProductVariantBySkuQuery(string Sku) : IRequest<ProductVariantResponse?>;
public record AddProductVariantCommand(Guid ProductId, ProductVariant Variant) : IRequest<ProductVariantResponse>;
public record UpdateProductVariantCommand(ProductVariant Variant) : IRequest<Unit>;
public record DeleteProductVariantCommand(Guid Id) : IRequest<Unit>;

public class GetProductVariantByIdQueryHandler : IRequestHandler<GetProductVariantByIdQuery, ProductVariantResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetProductVariantByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<ProductVariantResponse?> Handle(GetProductVariantByIdQuery request, CancellationToken cancellationToken)
    {
        var variant = await _unitOfWork.ProductVariants.GetByIdAsync(request.Id);
        return variant == null ? null : VariantMappings.ToResponse(variant);
    }
}

public class GetProductVariantBySkuQueryHandler : IRequestHandler<GetProductVariantBySkuQuery, ProductVariantResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetProductVariantBySkuQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<ProductVariantResponse?> Handle(GetProductVariantBySkuQuery request, CancellationToken cancellationToken)
    {
        var variant = await _unitOfWork.ProductVariants.GetBySkuAsync(request.Sku);
        return variant == null ? null : VariantMappings.ToResponse(variant);
    }
}

public class AddProductVariantCommandHandler : IRequestHandler<AddProductVariantCommand, ProductVariantResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public AddProductVariantCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<ProductVariantResponse> Handle(AddProductVariantCommand request, CancellationToken cancellationToken)
    {
        request.Variant.ProductId = request.ProductId;
        if (await _unitOfWork.ProductVariants.GetBySkuAsync(request.Variant.Sku) != null)
            throw new InvalidOperationException($"Product variant with SKU {request.Variant.Sku} already exists.");

        await _unitOfWork.ProductVariants.AddAsync(request.Variant);
        await _unitOfWork.SaveChangesAsync();
        return VariantMappings.ToResponse(request.Variant);
    }
}

public class UpdateProductVariantCommandHandler : IRequestHandler<UpdateProductVariantCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateProductVariantCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<Unit> Handle(UpdateProductVariantCommand request, CancellationToken cancellationToken)
    {
        var existingVariant = await _unitOfWork.ProductVariants.GetByIdAsync(request.Variant.Id);
        if (existingVariant != null)
        {
            if (existingVariant.Sku != request.Variant.Sku && await _unitOfWork.ProductVariants.GetBySkuAsync(request.Variant.Sku) != null)
                throw new InvalidOperationException($"Product variant with SKU {request.Variant.Sku} already exists.");

            existingVariant.Color = request.Variant.Color;
            existingVariant.ColorCode = request.Variant.ColorCode;
            existingVariant.Size = request.Variant.Size;
            existingVariant.Sku = request.Variant.Sku;
            existingVariant.CurrentPrice = request.Variant.CurrentPrice;
            existingVariant.IsActive = request.Variant.IsActive;
            existingVariant.IsLimitedEdition = request.Variant.IsLimitedEdition;
            existingVariant.LastModifiedDate = DateTime.UtcNow;
            await _unitOfWork.ProductVariants.UpdateAsync(existingVariant);
            await _unitOfWork.SaveChangesAsync();
        }
        return Unit.Value;
    }
}

public class DeleteProductVariantCommandHandler : IRequestHandler<DeleteProductVariantCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteProductVariantCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<Unit> Handle(DeleteProductVariantCommand request, CancellationToken cancellationToken)
    {
        var variant = await _unitOfWork.ProductVariants.GetByIdAsync(request.Id);
        if (variant != null)
        {
            await _unitOfWork.ProductVariants.DeleteAsync(variant);
            await _unitOfWork.SaveChangesAsync();
        }
        return Unit.Value;
    }
}

internal static class VariantMappings
{
    public static ProductVariantResponse ToResponse(ProductVariant variant)
    {
        return new ProductVariantResponse
        {
            Id = variant.Id,
            ProductId = variant.ProductId,
            Color = variant.Color,
            ColorCode = variant.ColorCode,
            Size = variant.Size,
            Sku = variant.Sku,
            CurrentPrice = variant.CurrentPrice,
            IsActive = variant.IsActive,
            IsLimitedEdition = variant.IsLimitedEdition,
            ProductName = variant.Product?.Name
        };
    }
}
