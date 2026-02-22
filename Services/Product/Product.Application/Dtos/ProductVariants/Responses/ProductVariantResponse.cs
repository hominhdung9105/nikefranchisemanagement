using System;

namespace Product.Application.Dtos.ProductVariants.Responses
{
    public class ProductVariantResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
        public string? ColorCode { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; }
        public bool IsLimitedEdition { get; set; }
    }
}
