using Microsoft.EntityFrameworkCore;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Product.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace Product.Infrastructure.Repositories
{
    public class ProductVariantRepository : GenericRepository<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(ProductDbContext context) : base(context)
        {
        }

        public async Task<ProductVariant?> GetBySkuAsync(string sku)
        {
            return await _context.ProductVariants
                .FirstOrDefaultAsync(v => v.Sku == sku);
        }
    }
}
