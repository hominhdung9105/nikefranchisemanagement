using Product.Application.Dtos.Categories.Requests;
using Product.Application.Dtos.Categories.Responses;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
        {
            var category = new Category
            {
                Name = request.Name,
                ParentCategoryId = request.ParentCategoryId
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return MapToResponse(category);
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category != null)
            {
                await _unitOfWork.Categories.DeleteAsync(category);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return categories.Select(MapToResponse);
        }

        public async Task<IEnumerable<CategoryResponse>> GetCategoryTreeAsync()
        {
            var rootCategories = await _unitOfWork.Categories.GetRootCategoriesAsync();
            return rootCategories.Select(MapToResponseWithSubCategories);
        }

        public async Task<CategoryResponse?> GetCategoryByIdAsync(Guid id)
        {
            var category = await _unitOfWork.Categories.GetCategoryWithSubCategoriesAsync(id);
            return category == null ? null : MapToResponse(category);
        }

        public async Task UpdateCategoryAsync(UpdateCategoryRequest request)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
            if (category != null)
            {
                category.Name = request.Name;
                category.ParentCategoryId = request.ParentCategoryId;
                category.LastModifiedDate = DateTime.UtcNow;

                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        private CategoryResponse MapToResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                ParentCategoryId = category.ParentCategoryId,
                ParentCategoryName = category.ParentCategory?.Name,
                SubCategories = category.SubCategories.Select(MapToResponse).ToList()
            };
        }

        private CategoryResponse MapToResponseWithSubCategories(Category category)
        {
             return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                ParentCategoryId = category.ParentCategoryId,
                ParentCategoryName = category.ParentCategory?.Name,
                SubCategories = category.SubCategories.Select(MapToResponseWithSubCategories).ToList()
            };
        }
    }
}
