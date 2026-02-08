using System;

namespace Product.Application.Dtos.ProductImages.Requests
{
    public class UpdateProductImageRequest
    {
        public Guid Id { get; set; }
        public bool IsMain { get; set; }
        public Guid? ProductVariantId { get; set; }
    }
}
