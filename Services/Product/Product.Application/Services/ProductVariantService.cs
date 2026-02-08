using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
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
                // Check if SKU is changed and unique
                if (existingVariant.Sku != variant.Sku)
                {
                     if (await _unitOfWork.ProductVariants.GetBySkuAsync(variant.Sku) != null)
                    {
                        throw new InvalidOperationException($"Product variant with SKU {variant.Sku} already exists.");
                    }
                }

                existingVariant.Color = variant.Color;
                existingVariant.Size = variant.Size;
                existingVariant.Sku = variant.Sku;
                existingVariant.InventoryQuantity = variant.InventoryQuantity;
                existingVariant.CurrentPrice = variant.CurrentPrice;
                existingVariant.LastModifiedDate = DateTime.UtcNow;

                await _unitOfWork.ProductVariants.UpdateAsync(existingVariant);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task UpdateVariantStockAsync(Guid variantId, int quantityChange)
        {
            var variant = await _unitOfWork.ProductVariants.GetByIdAsync(variantId);
            if (variant != null)
            {
                variant.InventoryQuantity += quantityChange;
                if (variant.InventoryQuantity < 0)
                {
                    throw new InvalidOperationException("Inventory quantity cannot be negative.");
                }
                variant.LastModifiedDate = DateTime.UtcNow;
                await _unitOfWork.ProductVariants.UpdateAsync(variant);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
