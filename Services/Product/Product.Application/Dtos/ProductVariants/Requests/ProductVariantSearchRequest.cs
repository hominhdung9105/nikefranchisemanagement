namespace Product.Application.Dtos.ProductVariants.Requests
{
    public class ProductVariantSearchRequest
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
