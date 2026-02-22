using System;

namespace Product.Application.Dtos.ProductVariants.Requests
{
    public class CreateProductVariantRequest
    {
        public Guid ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
        public string? ColorCode { get; set; }
        public string Size { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsLimitedEdition { get; set; } = false;
    }
}
