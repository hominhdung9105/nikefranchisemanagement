using System;

namespace Product.Application.Dtos.ProductImages.Requests
{
    public class CreateProductImageRequest
    {
        public Guid ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string Url { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsMain { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }
}
