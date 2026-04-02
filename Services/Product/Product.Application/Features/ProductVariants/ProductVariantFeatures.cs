using MediatR;
using Product.Application.Dtos.ProductImages.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Product.Application.Features.ProductVariants;

public record GetProductVariantByIdQuery(Guid Id) : IRequest<ApiResponse<ProductVariantResponse>>;
public record GetProductVariantBySkuQuery(string Sku) : IRequest<ApiResponse<ProductVariantResponse>>;
public record GetAllProductVariantIdsQuery() : IRequest<ApiResponse<IReadOnlyList<Guid>>>;
public record GetAllActiveProductVariantIdsQuery() : IRequest<ApiResponse<IReadOnlyList<Guid>>>;
public record GetProductVariantInventoryMetadataBatchQuery(IReadOnlyCollection<Guid> VariantIds)
    : IRequest<ApiResponse<IReadOnlyList<ProductVariantInventoryMetadataResponse>>>;
public record AddProductVariantCommand(Guid ProductId, ProductVariant Variant) : IRequest<ApiResponse<ProductVariantResponse>>;
public record UpdateProductVariantCommand(ProductVariant Variant) : IRequest<Unit>;
public record DeleteProductVariantCommand(Guid Id) : IRequest<Unit>;

public class ProductVariantInventoryMetadataResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? ColorCode { get; set; }
    public string Size { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public List<ProductImageResponse> Images { get; set; } = new();
}

public class GetProductVariantByIdQueryHandler : IRequestHandler<GetProductVariantByIdQuery, ApiResponse<ProductVariantResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductVariantByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ProductVariantResponse>> Handle(GetProductVariantByIdQuery request, CancellationToken cancellationToken)
    {
        var variant = await _unitOfWork.ProductVariants.GetByIdAsync(request.Id);
        if (variant == null)
            throw new ApiException(ResponseError.ProductVariantNotFound);

        return ApiResponse<ProductVariantResponse>.Success(VariantMappings.ToResponse(variant));
    }
}

public class GetProductVariantBySkuQueryHandler : IRequestHandler<GetProductVariantBySkuQuery, ApiResponse<ProductVariantResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductVariantBySkuQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ProductVariantResponse>> Handle(GetProductVariantBySkuQuery request, CancellationToken cancellationToken)
    {
        var variant = await _unitOfWork.ProductVariants.GetBySkuAsync(request.Sku);
        if (variant == null)
            throw new ApiException(ResponseError.ProductVariantNotFound);

        return ApiResponse<ProductVariantResponse>.Success(VariantMappings.ToResponse(variant));
    }
}

public class GetAllActiveProductVariantIdsQueryHandler
    : IRequestHandler<GetAllActiveProductVariantIdsQuery, ApiResponse<IReadOnlyList<Guid>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllActiveProductVariantIdsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<Guid>>> Handle(
        GetAllActiveProductVariantIdsQuery request,
        CancellationToken cancellationToken)
    {
        var variantIds = await _unitOfWork.ProductVariants.GetAllActiveIdsAsync();
        return ApiResponse<IReadOnlyList<Guid>>.Success(variantIds);
    }
}

public class GetAllProductVariantIdsQueryHandler
    : IRequestHandler<GetAllProductVariantIdsQuery, ApiResponse<IReadOnlyList<Guid>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllProductVariantIdsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<Guid>>> Handle(
        GetAllProductVariantIdsQuery request,
        CancellationToken cancellationToken)
    {
        var variantIds = await _unitOfWork.ProductVariants.GetAllIdsAsync();
        return ApiResponse<IReadOnlyList<Guid>>.Success(variantIds);
    }
}

public class GetProductVariantInventoryMetadataBatchQueryHandler
    : IRequestHandler<GetProductVariantInventoryMetadataBatchQuery, ApiResponse<IReadOnlyList<ProductVariantInventoryMetadataResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductVariantInventoryMetadataBatchQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IReadOnlyList<ProductVariantInventoryMetadataResponse>>> Handle(
        GetProductVariantInventoryMetadataBatchQuery request,
        CancellationToken cancellationToken)
    {
        if (request.VariantIds.Count == 0)
        {
            return ApiResponse<IReadOnlyList<ProductVariantInventoryMetadataResponse>>.Success(
                Array.Empty<ProductVariantInventoryMetadataResponse>());
        }

        var variants = await _unitOfWork.ProductVariants.GetByIdsWithProductDataAsync(request.VariantIds);
        var responses = variants
            .Select(VariantMappings.ToInventoryMetadataResponse)
            .ToList();

        return ApiResponse<IReadOnlyList<ProductVariantInventoryMetadataResponse>>.Success(responses);
    }
}

public class AddProductVariantCommandHandler : IRequestHandler<AddProductVariantCommand, ApiResponse<ProductVariantResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddProductVariantCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ProductVariantResponse>> Handle(AddProductVariantCommand request, CancellationToken cancellationToken)
    {
        request.Variant.ProductId = request.ProductId;
        if (await _unitOfWork.ProductVariants.GetBySkuAsync(request.Variant.Sku) != null)
            throw new ApiException(ResponseError.ProductVariantSkuAlreadyExists);

        await _unitOfWork.ProductVariants.AddAsync(request.Variant);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<ProductVariantResponse>.Success(VariantMappings.ToResponse(request.Variant));
    }
}

public class UpdateProductVariantCommandHandler : IRequestHandler<UpdateProductVariantCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductVariantCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(UpdateProductVariantCommand request, CancellationToken cancellationToken)
    {
        var existingVariant = await _unitOfWork.ProductVariants.GetByIdAsync(request.Variant.Id);
        if (existingVariant == null)
            throw new ApiException(ResponseError.ProductVariantNotFound);

        if (existingVariant.Sku != request.Variant.Sku && await _unitOfWork.ProductVariants.GetBySkuAsync(request.Variant.Sku) != null)
            throw new ApiException(ResponseError.ProductVariantSkuAlreadyExists);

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
        if (variant == null)
            throw new ApiException(ResponseError.ProductVariantNotFound);

        await _unitOfWork.ProductVariants.DeleteAsync(variant);
        await _unitOfWork.SaveChangesAsync();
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

    public static ProductVariantInventoryMetadataResponse ToInventoryMetadataResponse(ProductVariant variant)
    {
        var images = variant.Product?.Images?
            .OrderByDescending(image => image.IsMain)
            .ThenBy(image => image.SortOrder)
            .Select(image => new ProductImageResponse
            {
                Id = image.Id,
                ProductId = image.ProductId,
                ProductVariantId = image.ProductVariantId,
                Url = image.Url,
                AltText = image.AltText,
                IsMain = image.IsMain,
                SortOrder = image.SortOrder
            })
            .ToList() ?? new List<ProductImageResponse>();

        return new ProductVariantInventoryMetadataResponse
        {
            Id = variant.Id,
            ProductId = variant.ProductId,
            ProductName = variant.Product?.Name ?? string.Empty,
            Color = variant.Color,
            ColorCode = variant.ColorCode,
            Size = variant.Size,
            Sku = variant.Sku,
            CurrentPrice = variant.CurrentPrice,
            Images = images
        };
    }
}
