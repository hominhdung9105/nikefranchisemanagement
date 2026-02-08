using System;
using System.Collections.Generic;
using Product.Application.Dtos.Categories.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Application.Dtos.ProductImages.Responses;

namespace Product.Application.Dtos.Products.Responses
{
    public class ProductResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Technology { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<ProductVariantResponse> Variants { get; set; } = new List<ProductVariantResponse>();
        public List<ProductImageResponse> Images { get; set; } = new List<ProductImageResponse>();
    }
}
