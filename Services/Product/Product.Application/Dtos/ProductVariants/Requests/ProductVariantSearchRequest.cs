using Shared.Common.Dtos;

namespace Product.Application.Dtos.ProductVariants.Requests
{
    public class ProductVariantSearchRequest : PaginationRequest
    {
        /// <summary>
        /// Search term for SKU or color
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by product ID
        /// </summary>
        public Guid? ProductId { get; set; }

        /// <summary>
        /// Filter by color
        /// </summary>
        public string? Color { get; set; }

        /// <summary>
        /// Filter by size
        /// </summary>
        public string? Size { get; set; }

        /// <summary>
        /// Filter by active status
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Filter limited edition only
        /// </summary>
        public bool? IsLimitedEdition { get; set; }

        /// <summary>
        /// Minimum price filter
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter
        /// </summary>
        public decimal? MaxPrice { get; set; }

    }
}
