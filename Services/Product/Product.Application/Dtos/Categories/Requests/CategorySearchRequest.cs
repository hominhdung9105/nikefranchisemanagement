namespace Product.Application.Dtos.Categories.Requests
{
    public class CategorySearchRequest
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

        /// <summary>
        /// Page number for pagination (default: 1)
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Page size for pagination (default: 20, max: 100)
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
