using Microsoft.EntityFrameworkCore;
using Product.Application.Dtos.Products.Requests;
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

        public async Task<(IEnumerable<Domain.Entities.Product> Items, int TotalCount)> SearchAdvancedAsync(ProductSearchRequest request)
        {
            var query = _context.Products
                .Include(p => p.CategoryMappings).ThenInclude(m => m.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .AsQueryable();

            if (request.Status.HasValue)
            {
                query = query.Where(p => p.Status == request.Status.Value);
            }
            else
            {
                query = query.Where(p => p.Status == Domain.Enums.ProductStatus.Active);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    p.Code.ToLower().Contains(searchLower) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchLower)));
            }

            if (request.CategoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryMappings.Any(cm => cm.CategoryId == request.CategoryId.Value));
            }

            if (request.Gender.HasValue)
            {
                query = query.Where(p => p.Gender == request.Gender.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.BasePrice >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.BasePrice <= request.MaxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Technology))
            {
                var techLower = request.Technology.ToLower();
                query = query.Where(p =>
                    p.Technology != null && p.Technology.ToLower().Contains(techLower));
            }

            if (request.Sizes != null && request.Sizes.Any())
            {
                var sizesLower = request.Sizes.Select(s => s.ToLower()).ToList();
                query = query.Where(p => p.Variants.Any(v => v.Size != null && sizesLower.Contains(v.Size.ToLower())));
            }

            if (request.Colors != null && request.Colors.Any())
            {
                var colorsLower = request.Colors.Select(c => c.ToLower()).ToList();
                query = query.Where(p => p.Variants.Any(v => v.Color != null && colorsLower.Contains(v.Color.ToLower())));
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                switch (request.SortBy.ToLower())
                {
                    case "price":
                        query = request.IsDescending ? query.OrderByDescending(p => p.BasePrice) : query.OrderBy(p => p.BasePrice);
                        break;
                    case "name":
                        query = request.IsDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name);
                        break;
                    case "createddate":
                        query = request.IsDescending ? query.OrderByDescending(p => p.CreatedDate) : query.OrderBy(p => p.CreatedDate);
                        break;
                    default:
                        query = request.IsDescending ? query.OrderByDescending(p => p.CreatedDate) : query.OrderBy(p => p.CreatedDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.CreatedDate);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
