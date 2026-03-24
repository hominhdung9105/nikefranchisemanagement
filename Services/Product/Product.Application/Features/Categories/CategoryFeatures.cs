using MediatR;
using Product.Application.Dtos.Categories.Requests;
using Product.Application.Dtos.Categories.Responses;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Shared.Common.Dtos;

namespace Product.Application.Features.Categories;

public record GetAllCategoriesQuery : IRequest<IEnumerable<CategoryResponse>>;
public record SearchCategoriesQuery(CategorySearchRequest Request) : IRequest<PagedResult<CategoryResponse>>;
public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryResponse?>;
public record GetCategoryTreeQuery : IRequest<IEnumerable<CategoryResponse>>;
public record CreateCategoryCommand(CreateCategoryRequest Request) : IRequest<CategoryResponse>;
public record UpdateCategoryCommand(UpdateCategoryRequest Request) : IRequest<Unit>;
public record DeleteCategoryCommand(Guid Id) : IRequest<Unit>;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetAllCategoriesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<IEnumerable<CategoryResponse>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        => (await _unitOfWork.Categories.GetAllAsync()).Select(CategoryMappings.ToCategoryResponse);
}

public class SearchCategoriesQueryHandler : IRequestHandler<SearchCategoriesQuery, PagedResult<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SearchCategoriesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<PagedResult<CategoryResponse>> Handle(SearchCategoriesQuery request, CancellationToken cancellationToken)
    {
        request.Request.Page = Math.Max(1, request.Request.Page);
        request.Request.PageSize = Math.Clamp(request.Request.PageSize, 1, 100);
        var allCategories = await _unitOfWork.Categories.GetAllAsync();
        var query = allCategories.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Request.SearchTerm))
        {
            var searchLower = request.Request.SearchTerm.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(searchLower));
        }

        if (request.Request.ParentCategoryId.HasValue)
            query = query.Where(c => c.ParentCategoryId == request.Request.ParentCategoryId.Value);

        if (request.Request.RootOnly == true)
            query = query.Where(c => c.ParentCategoryId == null);

        var totalCount = query.Count();
        var items = query.Skip((request.Request.Page - 1) * request.Request.PageSize)
            .Take(request.Request.PageSize)
            .Select(CategoryMappings.ToCategoryResponse)
            .ToList();

        return new PagedResult<CategoryResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Request.Page,
            PageSize = request.Request.PageSize
        };
    }
}

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<CategoryResponse?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetCategoryWithSubCategoriesAsync(request.Id);
        return category == null ? null : CategoryMappings.ToCategoryResponse(category);
    }
}

public class GetCategoryTreeQueryHandler : IRequestHandler<GetCategoryTreeQuery, IEnumerable<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCategoryTreeQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<IEnumerable<CategoryResponse>> Handle(GetCategoryTreeQuery request, CancellationToken cancellationToken)
        => (await _unitOfWork.Categories.GetRootCategoriesAsync()).Select(CategoryMappings.ToCategoryTreeResponse);
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category { Name = request.Request.Name, ParentCategoryId = request.Request.ParentCategoryId };
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return CategoryMappings.ToCategoryResponse(category);
    }
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Request.Id);
        if (category != null)
        {
            category.Name = request.Request.Name;
            category.ParentCategoryId = request.Request.ParentCategoryId;
            category.LastModifiedDate = DateTime.UtcNow;
            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }
        return Unit.Value;
    }
}

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
        if (category != null)
        {
            await _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }
        return Unit.Value;
    }
}

internal static class CategoryMappings
{
    public static CategoryResponse ToCategoryResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            SubCategories = category.SubCategories.Select(ToCategoryResponse).ToList()
        };
    }

    public static CategoryResponse ToCategoryTreeResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            SubCategories = category.SubCategories.Select(ToCategoryTreeResponse).ToList()
        };
    }
}
