using System.ComponentModel.DataAnnotations;

namespace Order.Application.Dtos.Cart
{
    public class UpdateCartItemRequest
    {
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
