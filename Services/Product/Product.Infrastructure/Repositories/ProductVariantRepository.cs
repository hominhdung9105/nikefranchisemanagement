using Microsoft.EntityFrameworkCore;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Product.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Infrastructure.Repositories
{
    public class ProductVariantRepository : GenericRepository<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(ProductDbContext context) : base(context)
        {
        }

        // Override to include Product navigation
        public new async Task<ProductVariant?> GetByIdAsync(Guid id)
        {
            return await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<ProductVariant?> GetBySkuAsync(string sku)
        {
            return await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Sku == sku);
        }

        public async Task<IReadOnlyList<Guid>> GetAllIdsAsync()
        {
            return await _context.ProductVariants
                .AsNoTracking()
                .Select(v => v.Id)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Guid>> GetAllActiveIdsAsync()
        {
            return await _context.ProductVariants
                .AsNoTracking()
                .Where(v => v.IsActive)
                .Select(v => v.Id)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<ProductVariant>> GetByIdsWithProductDataAsync(IEnumerable<Guid> variantIds)
        {
            var ids = variantIds
                .Distinct()
                .ToList();

            if (ids.Count == 0)
            {
                return Array.Empty<ProductVariant>();
            }

            return await _context.ProductVariants
                .AsNoTracking()
                .Include(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Where(v => ids.Contains(v.Id))
                .ToListAsync();
        }
    }
}
