using System;
using System.ComponentModel.DataAnnotations;

namespace Order.Application.Dtos.Cart
{
    public class UpdateCartItemVariantRequest
    {
        [Required]
        public Guid NewProductVariantId { get; set; }
    }
}
