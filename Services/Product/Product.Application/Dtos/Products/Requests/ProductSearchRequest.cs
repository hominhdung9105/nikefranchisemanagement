using Product.Domain.Enums;
using System.Collections.Generic;

namespace Product.Application.Dtos.Products.Requests
{
    public class ProductSearchRequest
    {
        /// <summary>
        /// Search term for product name, code, or description
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by category ID
        /// </summary>
        public Guid? CategoryId { get; set; }

        /// <summary>
        /// Filter by gender (Unisex, Men, Women, Kids)
        /// </summary>
        public ProductGender? Gender { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Filter by technology (e.g., "Air Max", "React", "Flyknit")
        /// </summary>
        public string? Technology { get; set; }

        /// <summary>
        /// Filter by product status
        /// </summary>
        public ProductStatus? Status { get; set; }

        /// <summary>
        /// Page number for pagination (default: 1)
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Page size for pagination (default: 20, max: 100)
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// Field to sort by (e.g., Price, Name, CreatedDate)
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// True for descending order, false for ascending
        /// </summary>
        public bool IsDescending { get; set; }

        /// <summary>
        /// Filter by specific sizes
        /// </summary>
        public List<string>? Sizes { get; set; }

        /// <summary>
        /// Filter by specific colors
        /// </summary>
        public List<string>? Colors { get; set; }
    }
}
