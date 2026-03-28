using Shared.Common.Dtos;

namespace Product.Application.Dtos.Categories.Requests
{
    public class CategorySearchRequest : PaginationRequest
    {
        /// <summary>
        /// Search term for category name
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by parent category ID (null for root categories)
        /// </summary>
        public Guid? ParentCategoryId { get; set; }

        /// <summary>
        /// Include only root categories (those without parent)
        /// </summary>
        public bool? RootOnly { get; set; }

    }
}
