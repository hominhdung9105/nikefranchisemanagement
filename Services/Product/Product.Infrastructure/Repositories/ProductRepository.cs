using Microsoft.EntityFrameworkCore;
using Product.Application.Interface.Repositories;
using Product.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Domain.Entities.Product>, IProductRepository
    {
        public ProductRepository(ProductDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetAllWithDetailsAsync()
        {
            return await _context.Products
                .Include(p => p.CategoryMappings).ThenInclude(m => m.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<Domain.Entities.Product?> GetByCodeAsync(string code)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Code == code);
        }

        public async Task<Domain.Entities.Product?> GetProductWithDetailsAsync(Guid id)
        {
            return await _context.Products
                .Include(p => p.CategoryMappings).ThenInclude(m => m.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetProductsByCategoryAsync(Guid categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryMappings.Any(m => m.CategoryId == categoryId))
                .Include(p => p.CategoryMappings).ThenInclude(m => m.Category)
                .ToListAsync();
        }

        public async Task<bool> IsProductCodeUniqueAsync(string code)
        {
            return !await _context.Products
                .AnyAsync(p => p.Code == code);
        }

        public async Task<IEnumerable<Domain.Entities.Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            return await _context.Products
                .Where(p => p.Name.Contains(searchTerm) || p.Code.Contains(searchTerm))
                .Include(p => p.CategoryMappings).ThenInclude(m => m.Category)
                .ToListAsync();
        }
    }
}
