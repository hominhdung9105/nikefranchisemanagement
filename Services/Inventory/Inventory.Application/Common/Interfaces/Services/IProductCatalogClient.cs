using Inventory.Application.Features.Common.Dtos;

namespace Inventory.Application.Common.Interfaces.Services;

public interface IProductCatalogClient
{
    Task<ProductVariantDetailsDto?> GetVariantByIdAsync(Guid variantId, CancellationToken cancellationToken = default);
    Task<ProductDetailsDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductVariantInventoryMetadataDto>> GetVariantsByIdsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> GetAllVariantIdsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> GetAllActiveVariantIdsAsync(CancellationToken cancellationToken = default);
}
