
namespace EcommerceManagment.Application.Dto.Cart.Request
{
    public class RequestUpdateCartDto
    {
        public Guid CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}
