using System;
using System.Collections.Generic;
using System.Linq;

namespace Order.Application.Dtos.Cart
{
    public class CartDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }

        public IReadOnlyList<CartItemDto> Items { get; set; } = new List<CartItemDto>();

        /// <summary>
        /// Total number of items in cart (sum of quantities)
        /// </summary>
        public int TotalItems => Items.Sum(i => i.Quantity);

        /// <summary>
        /// Total price of all items in cart (sum of Price * Quantity)
        /// </summary>
        public decimal TotalAmount => Items.Sum(i => i.SubTotal);
    }
}
