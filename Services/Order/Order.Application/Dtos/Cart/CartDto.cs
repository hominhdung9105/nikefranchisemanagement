using System;
using System.Collections.Generic;

namespace Order.Application.Dtos.Cart
{
    public class CartDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        
        public IReadOnlyList<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
