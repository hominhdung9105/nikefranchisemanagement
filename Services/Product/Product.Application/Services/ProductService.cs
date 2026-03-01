using Product.Application.Dtos.Categories.Responses;
using Product.Application.Dtos.ProductImages.Responses;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Dtos.Products.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Shared.Common.Dtos;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            if (!await _unitOfWork.Products.IsProductCodeUniqueAsync(request.Code))
            {
                throw new InvalidOperationException($"Product with code {request.Code} already exists.");
            }

            var product = new Domain.Entities.Product
            {
                Name = request.Name,
                Description = request.Description,
                Code = request.Code,
                Technology = request.Technology,
                Gender = request.Gender,
                BasePrice = request.BasePrice,
                Status = request.Status,
                WarrantyPolicyId = request.WarrantyPolicyId,
                ReturnPolicyId = request.ReturnPolicyId,
                CategoryMappings = request.CategoryIds
                    .Select(cid => new ProductCategoryMapping { CategoryId = cid })
                    .ToList()
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return MapToResponse(product);
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product != null)
            {
                await _unitOfWork.Products.DeleteAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<ProductListItemResponse>> GetAllProductsAsync(int page = 1, int pageSize = 20)
        {
            // Validate and adjust pagination parameters
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var allProducts = await _unitOfWork.Products.GetAllWithDetailsAsync();

            // Filter only active products
            var query = allProducts.Where(p => p.Status == Domain.Enums.ProductStatus.Active);

            // Get total count before pagination
            var totalCount = query.Count();

            // Apply pagination and map to simple response
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => {
                    var activeVariants = p.Variants?.Where(v => v.IsActive).ToList();
                    var hasActiveVariants = activeVariants?.Any() == true;

                    // Calculate min/max price from active variants, fallback to base price
                    var minPrice = hasActiveVariants 
                        ? activeVariants!.Min(v => v.CurrentPrice) 
                        : p.BasePrice;
                    var maxPrice = hasActiveVariants 
                        ? activeVariants!.Max(v => v.CurrentPrice) 
                        : p.BasePrice;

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
                })
                .ToList();

            return new PagedResult<ProductListItemResponse>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(Guid categoryId)
        {
            var products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId);
            return products.Select(MapToResponse);
        }

        public async Task<ProductResponse?> GetProductByIdAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
            return product == null ? null : MapToResponse(product);
        }

        public async Task<IEnumerable<ProductResponse>> SearchProductsAsync(string searchTerm)
        {
            var products = await _unitOfWork.Products.SearchProductsAsync(searchTerm);
            return products.Select(MapToResponse);
        }

        public async Task UpdateProductAsync(UpdateProductRequest request)
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(request.Id);
            if (product != null)
            {
                product.Name = request.Name;
                product.Description = request.Description;
                product.Code = request.Code;
                product.Technology = request.Technology;
                product.Gender = request.Gender;
                product.BasePrice = request.BasePrice;
                product.Status = request.Status;
                product.WarrantyPolicyId = request.WarrantyPolicyId;
                product.ReturnPolicyId = request.ReturnPolicyId;
                product.LastModifiedDate = DateTime.UtcNow;

                product.CategoryMappings.Clear();
                foreach (var cid in request.CategoryIds)
                {
                    product.CategoryMappings.Add(new ProductCategoryMapping { ProductId = product.Id, CategoryId = cid });
                }

                await _unitOfWork.Products.UpdateAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<ProductResponse>> SearchProductsAdvancedAsync(ProductSearchRequest request)
        {
            // Validate and adjust pagination parameters
            request.Page = Math.Max(1, request.Page);
            request.PageSize = Math.Clamp(request.PageSize, 1, 100);

            // Get all products with details
            var allProducts = await _unitOfWork.Products.GetAllWithDetailsAsync();

            // Apply filters
            var query = allProducts.AsEnumerable();

            // Filter by search term (name, code, description)
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.Code.ToLower().Contains(searchLower) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchLower)));
            }

            // Filter by category
            if (request.CategoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryMappings.Any(cm => cm.CategoryId == request.CategoryId.Value));
            }

            // Filter by gender
            if (request.Gender.HasValue)
            {
                query = query.Where(p => p.Gender == request.Gender.Value);
            }

            // Filter by price range
            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.BasePrice >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.BasePrice <= request.MaxPrice.Value);
            }

            // Filter by technology
            if (!string.IsNullOrWhiteSpace(request.Technology))
            {
                var techLower = request.Technology.ToLower();
                query = query.Where(p =>
                    p.Technology != null && p.Technology.ToLower().Contains(techLower));
            }

            // Filter by status
            if (request.Status.HasValue)
            {
                query = query.Where(p => p.Status == request.Status.Value);
            }
            else
            {
                // By default, only show Active products
                query = query.Where(p => p.Status == Domain.Enums.ProductStatus.Active);
            }

            // Get total count before pagination
            var totalCount = query.Count();

            // Apply pagination
            var items = query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(MapToResponse)
                .ToList();

            return new PagedResult<ProductResponse>
            {
                Items = items,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task UpdateProductStatusAsync(Guid id, UpdateProductStatusRequest request)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                throw new InvalidOperationException($"Product with ID {id} not found.");
            }

            product.Status = request.Status;
            product.LastModifiedDate = DateTime.UtcNow;

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
        }

        private ProductResponse MapToResponse(Domain.Entities.Product product)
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
                WarrantyPolicyId = product.WarrantyPolicyId,
                ReturnPolicyId = product.ReturnPolicyId,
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
                    IsLimitedEdition = v.IsLimitedEdition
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
}
