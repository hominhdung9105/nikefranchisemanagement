using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Services
{
    public interface IProductVariantService
    {
        Task AddVariantAsync(Guid productId, ProductVariant variant);
        Task UpdateVariantAsync(ProductVariant variant);
        Task RemoveVariantAsync(Guid variantId);
        Task UpdateVariantStockAsync(Guid variantId, int quantityChange);
        Task<ProductVariant?> GetVariantByIdAsync(Guid id);
        Task<ProductVariant?> GetVariantBySkuAsync(string sku);
    }
}
