using Product.Domain.Entities;
using System.Threading.Tasks;

namespace Product.Application.Interface.Repositories
{
public interface IProductVariantRepository : IGenericRepository<ProductVariant>
{
    Task<ProductVariant?> GetBySkuAsync(string sku);
    Task<IReadOnlyList<Guid>> GetAllIdsAsync();
    Task<IReadOnlyList<Guid>> GetAllActiveIdsAsync();
    Task<IReadOnlyList<ProductVariant>> GetByIdsWithProductDataAsync(IEnumerable<Guid> variantIds);
}
}
