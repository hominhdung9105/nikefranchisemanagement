using System;

namespace Product.Application.Dtos.ProductVariants.Responses
{
    public class ProductVariantResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int InventoryQuantity { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}
