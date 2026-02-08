using System;

namespace Product.Application.Dtos.ProductImages.Responses
{
    public class ProductImageResponse
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsMain { get; set; }
        public Guid ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
    }
}
