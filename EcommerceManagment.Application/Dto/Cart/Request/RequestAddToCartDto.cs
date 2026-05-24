
namespace EcommerceManagment.Application.Dto.Cart.Request
{
    public class RequestAddToCartDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
