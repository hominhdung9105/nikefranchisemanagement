using System;

namespace Product.Domain.Entities
{
    public class ProductVariant : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public string Color { get; set; } = string.Empty;
        public string? ColorCode { get; set; } // HEX code, e.g. #FF0000
        public string Size { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsLimitedEdition { get; set; } = false;
    }
}
