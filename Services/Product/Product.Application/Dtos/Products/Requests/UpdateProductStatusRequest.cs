using Product.Domain.Enums;

namespace Product.Application.Dtos.Products.Requests
{
    public class UpdateProductStatusRequest
    {
        public ProductStatus Status { get; set; }
    }
}
