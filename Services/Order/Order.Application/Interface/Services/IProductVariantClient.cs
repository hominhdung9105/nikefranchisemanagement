using System;
using System.Threading.Tasks;
using Order.Application.Dtos.ExternalServices;

namespace Order.Application.Interface.Services
{
    /// <summary>
    /// Client for calling Product Service to get ProductVariant data
    /// </summary>
    public interface IProductVariantClient
    {
        Task<ProductVariantDto?> GetProductVariantByIdAsync(Guid variantId);
    }
}
