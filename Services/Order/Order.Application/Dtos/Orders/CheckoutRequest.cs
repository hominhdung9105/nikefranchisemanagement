using System;
using System.ComponentModel.DataAnnotations;

namespace Order.Application.Dtos.Orders
{
    public class CheckoutRequest
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public Guid StoreId { get; set; }

        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        /// <summary>
        /// Payment method: Online, COD
        /// </summary>
        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Online";
    }
}
