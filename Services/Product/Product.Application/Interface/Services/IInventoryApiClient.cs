using Product.Application.Dtos.ProductVariants.Responses;

namespace Product.Application.Interface.Services
{
    public interface IInventoryApiClient
    {
        Task<Dictionary<Guid, List<VariantStoreInfo>>> GetStoresByVariantIdsAsync(IEnumerable<Guid> variantIds);
    }
}
