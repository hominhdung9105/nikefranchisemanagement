using System;

namespace Product.Application.Dtos.ProductImages.Requests
{
    public class CreateProductImageRequest
    {
        public string Url { get; set; } = string.Empty;
        public bool IsMain { get; set; }
        public Guid ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
    }
}
