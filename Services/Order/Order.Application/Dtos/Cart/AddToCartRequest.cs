using System;
using System.ComponentModel.DataAnnotations;

namespace Order.Application.Dtos.Cart
{
    public class AddToCartRequest
    {
        [Required]
        public Guid ProductVariantId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        /// <summary>
        /// Store ID for snapshot data (inventory tracking per store)
        /// </summary>
        [Required]
        public Guid StoreId { get; set; }
    }
}
