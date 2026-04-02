using Product.Domain.Enums;

namespace Product.Application.Dtos.Products.Responses
{
    public class ProductListItemResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public string? MainImageUrl { get; set; }
        public ProductGender Gender { get; set; }
        public bool IsAvailable { get; set; }
    }
}
