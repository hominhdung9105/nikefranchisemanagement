using System;
using System.Collections.Generic;
using Product.Application.Dtos.Categories.Responses;
using Product.Application.Dtos.ProductImages.Responses;
using Product.Application.Dtos.ProductVariants.Responses;
using Product.Domain.Enums;

namespace Product.Application.Dtos.Products.Responses
{
    public class ProductResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? Technology { get; set; }
        public ProductGender Gender { get; set; }
        public decimal BasePrice { get; set; }
        public ProductStatus Status { get; set; }
        public Guid? WarrantyPolicyId { get; set; }
        public Guid? ReturnPolicyId { get; set; }
        public List<CategoryResponse> Categories { get; set; } = new List<CategoryResponse>();
        public List<ProductVariantResponse> Variants { get; set; } = new List<ProductVariantResponse>();
        public List<ProductImageResponse> Images { get; set; } = new List<ProductImageResponse>();
    }
}
