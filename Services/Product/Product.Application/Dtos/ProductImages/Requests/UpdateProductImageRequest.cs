using System;

namespace Product.Application.Dtos.ProductImages.Requests
{
    public class UpdateProductImageRequest
    {
        public Guid Id { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? AltText { get; set; }
        public bool IsMain { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }
}
