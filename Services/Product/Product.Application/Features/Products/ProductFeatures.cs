using MediatR;
using Product.Application.Dtos.Categories.Responses;
using Product.Application.Dtos.ProductImages.Responses;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Dtos.Products.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;

namespace Product.Application.Features.Products;

public record GetAllProductsQuery(PaginationRequest? Request = null) : IRequest<ApiResponse<PagedResult<ProductListItemResponse>>>;
public record GetProductByIdQuery(Guid Id) : IRequest<ApiResponse<ProductResponse>>;
public record GetProductsByCategoryQuery(Guid CategoryId) : IRequest<ApiResponse<IEnumerable<ProductResponse>>>;
public record SearchProductsQuery(string Term) : IRequest<ApiResponse<IEnumerable<ProductResponse>>>;
public record SearchProductsAdvancedQuery(ProductSearchRequest Request) : IRequest<ApiResponse<PagedResult<ProductResponse>>>;
public record CreateProductCommand(CreateProductRequest Request) : IRequest<ApiResponse<ProductResponse>>;
public record UpdateProductCommand(UpdateProductRequest Request) : IRequest<Unit>;
public record UpdateProductStatusCommand(Guid Id, UpdateProductStatusRequest Request) : IRequest<Unit>;
public record DeleteProductCommand(Guid Id) : IRequest<Unit>;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, ApiResponse<PagedResult<ProductListItemResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<ProductListItemResponse>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var pagination = request.Request ?? new PaginationRequest();
        var page = Math.Max(1, pagination.Page);
        var pageSize = Math.Clamp(pagination.PageSize, 1, 100);
        var allProducts = await _unitOfWork.Products.GetAllWithDetailsAsync();
        var query = allProducts.Where(p => p.Status == Product.Domain.Enums.ProductStatus.Active);
        var totalCount = query.Count();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).Select(p =>
        {
            var activeVariants = p.Variants?.Where(v => v.IsActive).ToList();
            var hasActiveVariants = activeVariants?.Any() == true;
            var minPrice = hasActiveVariants ? activeVariants!.Min(v => v.CurrentPrice) : p.BasePrice;
            var maxPrice = hasActiveVariants ? activeVariants!.Max(v => v.CurrentPrice) : p.BasePrice;

            return new ProductListItemResponse
            {
                Id = p.Id,
                Name = p.Name,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                MainImageUrl = p.Images?.FirstOrDefault(img => img.IsMain)?.Url,
                Gender = p.Gender,
                IsAvailable = hasActiveVariants
            };
        }).ToList();

        return ApiResponse<PagedResult<ProductListItemResponse>>.Success(new PagedResult<ProductListItemResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }
}

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ApiResponse<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryApiClient _inventoryApiClient;

    public GetProductByIdQueryHandler(IUnitOfWork unitOfWork, IInventoryApiClient inventoryApiClient)
    {
        _unitOfWork = unitOfWork;
        _inventoryApiClient = inventoryApiClient;
    }

    public async Task<ApiResponse<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(request.Id);
        if (product == null)
            throw new ApiException(ResponseError.ProductNotFound);

        var response = ProductMappings.ToProductResponse(product);
        var variantIds = response.Variants.Select(v => v.Id).ToList();
        if (variantIds.Count > 0)
        {
            var storeMap = await _inventoryApiClient.GetStoresByVariantIdsAsync(variantIds);
            foreach (var variant in response.Variants)
            {
                if (storeMap.TryGetValue(variant.Id, out var stores))
                    variant.Stores = stores;
            }
        }

        return ApiResponse<ProductResponse>.Success(response);
    }
}

public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, ApiResponse<IEnumerable<ProductResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsByCategoryQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IEnumerable<ProductResponse>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        => ApiResponse<IEnumerable<ProductResponse>>.Success(
            (await _unitOfWork.Products.GetProductsByCategoryAsync(request.CategoryId)).Select(ProductMappings.ToProductResponse).ToList());
}

public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, ApiResponse<IEnumerable<ProductResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchProductsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<IEnumerable<ProductResponse>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        => ApiResponse<IEnumerable<ProductResponse>>.Success(
            (await _unitOfWork.Products.SearchProductsAsync(request.Term)).Select(ProductMappings.ToProductResponse).ToList());
}

public class SearchProductsAdvancedQueryHandler : IRequestHandler<SearchProductsAdvancedQuery, ApiResponse<PagedResult<ProductResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchProductsAdvancedQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<PagedResult<ProductResponse>>> Handle(SearchProductsAdvancedQuery request, CancellationToken cancellationToken)
    {
        request.Request.Page = Math.Max(1, request.Request.Page);
        request.Request.PageSize = Math.Clamp(request.Request.PageSize, 1, 100);
        var result = await _unitOfWork.Products.SearchAdvancedAsync(request.Request);

        return ApiResponse<PagedResult<ProductResponse>>.Success(new PagedResult<ProductResponse>
        {
            Items = result.Items.Select(ProductMappings.ToProductResponse).ToList(),
            TotalCount = result.TotalCount,
            Page = request.Request.Page,
            PageSize = request.Request.PageSize
        });
    }
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ApiResponse<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ProductResponse>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (!await _unitOfWork.Products.IsProductCodeUniqueAsync(request.Request.Code))
            throw new ApiException(ResponseError.ProductCodeAlreadyExists);

        var product = new global::Product.Domain.Entities.Product
        {
            Name = request.Request.Name,
            Description = request.Request.Description,
            Code = request.Request.Code,
            Technology = request.Request.Technology,
            Gender = request.Request.Gender,
            BasePrice = request.Request.BasePrice,
            Status = request.Request.Status,
            CategoryMappings = request.Request.CategoryIds.Select(cid => new ProductCategoryMapping { CategoryId = cid }).ToList()
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<ProductResponse>.Success(ProductMappings.ToProductResponse(product));
    }
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(request.Request.Id);
        if (product == null)
            throw new ApiException(ResponseError.ProductNotFound);

        product.Name = request.Request.Name;
        product.Description = request.Request.Description;
        product.Code = request.Request.Code;
        product.Technology = request.Request.Technology;
        product.Gender = request.Request.Gender;
        product.BasePrice = request.Request.BasePrice;
        product.Status = request.Request.Status;
        product.LastModifiedDate = DateTime.UtcNow;
        product.CategoryMappings.Clear();
        foreach (var cid in request.Request.CategoryIds)
        {
            product.CategoryMappings.Add(new ProductCategoryMapping { ProductId = product.Id, CategoryId = cid });
        }

        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}

public class UpdateProductStatusCommandHandler : IRequestHandler<UpdateProductStatusCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductStatusCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(UpdateProductStatusCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id);
        if (product == null)
            throw new ApiException(ResponseError.ProductNotFound);

        product.Status = request.Request.Status;
        product.LastModifiedDate = DateTime.UtcNow;
        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id);
        if (product == null)
            throw new ApiException(ResponseError.ProductNotFound);

        await _unitOfWork.Products.DeleteAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}

internal static class ProductMappings
{
    public static ProductResponse ToProductResponse(global::Product.Domain.Entities.Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Code = product.Code,
            Technology = product.Technology,
            Gender = product.Gender,
            BasePrice = product.BasePrice,
            Status = product.Status,
            Categories = product.CategoryMappings?.Select(m => new CategoryResponse
            {
                Id = m.Category?.Id ?? m.CategoryId,
                Name = m.Category?.Name ?? string.Empty,
                ParentCategoryId = m.Category?.ParentCategoryId
            }).ToList() ?? new List<CategoryResponse>(),
            Variants = product.Variants?.Select(v => new ProductVariantResponse
            {
                Id = v.Id,
                ProductId = v.ProductId,
                Color = v.Color,
                ColorCode = v.ColorCode,
                Size = v.Size,
                Sku = v.Sku,
                CurrentPrice = v.CurrentPrice,
                IsActive = v.IsActive,
                IsLimitedEdition = v.IsLimitedEdition,
                ProductName = product.Name
            }).ToList() ?? new List<ProductVariantResponse>(),
            Images = product.Images?.Select(i => new ProductImageResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductVariantId = i.ProductVariantId,
                Url = i.Url,
                AltText = i.AltText,
                IsMain = i.IsMain,
                SortOrder = i.SortOrder
            }).ToList() ?? new List<ProductImageResponse>()
        };
    }
}
