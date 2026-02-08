using Product.Application.Dtos.Categories.Responses;
using Product.Application.Dtos.ProductImages.Responses;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Dtos.Products.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            var product = new Domain.Entities.Product
            {
                Name = request.Name,
                Description = request.Description,
                Code = request.Code,
                Technology = request.Technology,
                Gender = request.Gender,
                BasePrice = request.BasePrice,
                CategoryId = request.CategoryId
            };

            if (!await _unitOfWork.Products.IsProductCodeUniqueAsync(product.Code))
            {
                throw new InvalidOperationException($"Product with code {product.Code} already exists.");
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return MapToResponse(product);
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product != null)
            {
                await _unitOfWork.Products.DeleteAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            // Note: GetAllAsync usually doesn't include navigation properties by default unless overridden or specified.
            // For a full list with categories, we might need a specific repository method or accept lazy loading (if enabled) or explicit loading.
            // Assuming for now simple mapping, referencing Category might be null if not included.
            return products.Select(MapToResponse);
        }

        public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(Guid categoryId)
        {
            var products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId);
            return products.Select(MapToResponse);
        }

        public async Task<ProductResponse?> GetProductByIdAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
            return product == null ? null : MapToResponse(product);
        }

        public async Task<IEnumerable<ProductResponse>> SearchProductsAsync(string searchTerm)
        {
            var products = await _unitOfWork.Products.SearchProductsAsync(searchTerm);
            return products.Select(MapToResponse);
        }

        public async Task UpdateProductAsync(UpdateProductRequest request)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(request.Id);
            if (product != null)
            {
                product.Name = request.Name;
                product.Description = request.Description;
                product.Code = request.Code;
                product.Technology = request.Technology;
                product.Gender = request.Gender;
                product.BasePrice = request.BasePrice;
                product.CategoryId = request.CategoryId;
                product.LastModifiedDate = DateTime.UtcNow;

                await _unitOfWork.Products.UpdateAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        private ProductResponse MapToResponse(Domain.Entities.Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Code = product.Code,
                Technology = product.Technology,
                Gender = product.Gender,
                BasePrice = product.BasePrice,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                Variants = product.Variants?.Select(v => new ProductVariantResponse
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    InventoryQuantity = v.InventoryQuantity,
                    CurrentPrice = v.CurrentPrice
                }).ToList() ?? new List<ProductVariantResponse>(),
                Images = product.Images?.Select(i => new ProductImageResponse
                {
                    Id = i.Id,
                    Url = i.Url,
                    IsMain = i.IsMain,
                    ProductId = i.ProductId,
                    ProductVariantId = i.ProductVariantId
                }).ToList() ?? new List<ProductImageResponse>()
            };
        }
    }
}
