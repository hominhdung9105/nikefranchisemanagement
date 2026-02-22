using Product.Domain.Entities;
using System;

namespace Product.Application.Interface.Services
{
    public interface IProductVariantService
    {
        Task AddVariantAsync(Guid productId, ProductVariant variant);
        Task UpdateVariantAsync(ProductVariant variant);
        Task RemoveVariantAsync(Guid variantId);
        Task<ProductVariant?> GetVariantByIdAsync(Guid id);
        Task<ProductVariant?> GetVariantBySkuAsync(string sku);
    }
}
