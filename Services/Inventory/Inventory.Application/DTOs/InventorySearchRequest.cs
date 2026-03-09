namespace Inventory.Application.DTOs
{
    public class InventorySearchRequest
    {
        /// <summary>
        /// Search term for product variant SKU or name
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filter by store ID
        /// </summary>
        public Guid? StoreId { get; set; }

        /// <summary>
        /// Filter by product variant ID
        /// </summary>
        public Guid? ProductVariantId { get; set; }

        /// <summary>
        /// Minimum available quantity filter
        /// </summary>
        public int? MinQuantity { get; set; }

        /// <summary>
        /// Maximum available quantity filter
        /// </summary>
        public int? MaxQuantity { get; set; }

        /// <summary>
        /// Show only low stock items (quantity below threshold)
        /// </summary>
        public bool? IsLowStock { get; set; }

        /// <summary>
        /// Low stock threshold (default: 10)
        /// </summary>
        public int LowStockThreshold { get; set; } = 10;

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
