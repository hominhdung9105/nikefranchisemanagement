using System;

namespace Order.Application.Dtos.Cart
{
    public class CartItemDto
    {
        public Guid Id { get; set; }
        public Guid CartId { get; set; }
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }

        // Snapshot data
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid StoreId { get; set; }

        /// <summary>
        /// Subtotal for this item (Price * Quantity)
        /// </summary>
        public decimal SubTotal => Price * Quantity;
    }
}
