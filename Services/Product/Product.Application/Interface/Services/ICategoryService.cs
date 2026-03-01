using Product.Application.Dtos.Categories.Requests;
using Product.Application.Dtos.Categories.Responses;
using Shared.Common.Dtos;
using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Services
{
    public interface ICategoryService
    {
        Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest createCategoryRequest);
        Task UpdateCategoryAsync(UpdateCategoryRequest updateCategoryRequest);
        Task DeleteCategoryAsync(Guid id);
        Task<CategoryResponse?> GetCategoryByIdAsync(Guid id);
        Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync();
        Task<IEnumerable<CategoryResponse>> GetCategoryTreeAsync();
        Task<PagedResult<CategoryResponse>> SearchCategoriesAsync(CategorySearchRequest request);
    }
}
