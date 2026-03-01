using Shared.Common.Dtos;
using Product.Application.Dtos.ProductVariants.Requests;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Application.Services
{
    public class ProductVariantService : IProductVariantService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductVariantService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddVariantAsync(Guid productId, ProductVariant variant)
        {
            variant.ProductId = productId;
            if (await _unitOfWork.ProductVariants.GetBySkuAsync(variant.Sku) != null)
            {
                throw new InvalidOperationException($"Product variant with SKU {variant.Sku} already exists.");
            }

            await _unitOfWork.ProductVariants.AddAsync(variant);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ProductVariant?> GetVariantByIdAsync(Guid id)
        {
            return await _unitOfWork.ProductVariants.GetByIdAsync(id);
        }

        public async Task<ProductVariant?> GetVariantBySkuAsync(string sku)
        {
            return await _unitOfWork.ProductVariants.GetBySkuAsync(sku);
        }

        public async Task RemoveVariantAsync(Guid variantId)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(variantId);
            if (variant != null)
            {
                await _unitOfWork.ProductVariants.DeleteAsync(variant);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task UpdateVariantAsync(ProductVariant variant)
        {
            var existingVariant = await _unitOfWork.ProductVariants.GetByIdAsync(variant.Id);
            if (existingVariant != null)
            {
                if (existingVariant.Sku != variant.Sku)
                {
                    if (await _unitOfWork.ProductVariants.GetBySkuAsync(variant.Sku) != null)
                    {
                        throw new InvalidOperationException($"Product variant with SKU {variant.Sku} already exists.");
                    }
                }

                existingVariant.Color = variant.Color;
                existingVariant.ColorCode = variant.ColorCode;
                existingVariant.Size = variant.Size;
                existingVariant.Sku = variant.Sku;
                existingVariant.CurrentPrice = variant.CurrentPrice;
                existingVariant.IsActive = variant.IsActive;
                existingVariant.IsLimitedEdition = variant.IsLimitedEdition;
                existingVariant.LastModifiedDate = DateTime.UtcNow;

                await _unitOfWork.ProductVariants.UpdateAsync(existingVariant);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<PagedResult<ProductVariantResponse>> SearchVariantsAsync(ProductVariantSearchRequest request)
        {
            // Validate and adjust pagination parameters
            request.Page = Math.Max(1, request.Page);
            request.PageSize = Math.Clamp(request.PageSize, 1, 100);

            // Get all variants
            var allVariants = await _unitOfWork.ProductVariants.GetAllAsync();
            var query = allVariants.AsEnumerable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                query = query.Where(v =>
                    v.Sku.ToLower().Contains(searchLower) ||
                    (v.Color != null && v.Color.ToLower().Contains(searchLower)));
            }

            if (request.ProductId.HasValue)
            {
                query = query.Where(v => v.ProductId == request.ProductId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Color))
            {
                var colorLower = request.Color.ToLower();
                query = query.Where(v => v.Color != null && v.Color.ToLower().Contains(colorLower));
            }

            if (!string.IsNullOrWhiteSpace(request.Size))
            {
                var sizeLower = request.Size.ToLower();
                query = query.Where(v => v.Size != null && v.Size.ToLower().Contains(sizeLower));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(v => v.IsActive == request.IsActive.Value);
            }

            if (request.IsLimitedEdition.HasValue)
            {
                query = query.Where(v => v.IsLimitedEdition == request.IsLimitedEdition.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(v => v.CurrentPrice >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(v => v.CurrentPrice <= request.MaxPrice.Value);
            }

            // Get total count before pagination
            var totalCount = query.Count();

            // Apply pagination
            var items = query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(v => new ProductVariantResponse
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
                })
                .ToList();

            return new PagedResult<ProductVariantResponse>
            {
                Items = items,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
    }
}
