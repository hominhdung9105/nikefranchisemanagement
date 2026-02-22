using System;
using System.Collections.Generic;
using Product.Domain.Enums;

namespace Product.Application.Dtos.Products.Requests
{
    public class UpdateProductRequest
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
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
    }
}
