using System;

namespace Order.Application.Dtos.ExternalServices
{
    /// <summary>
    /// DTO for ProductVariant data from Product Service
    /// Used for capturing snapshot when adding to cart
    /// </summary>
    public class ProductVariantDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; }
        
        // Product info (included from Product Service response)
        public string ProductName { get; set; } = string.Empty;
    }
}
