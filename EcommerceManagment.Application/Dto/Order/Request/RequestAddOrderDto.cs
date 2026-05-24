

namespace EcommerceManagment.Application.Dto.Order.Request
{
    public class RequestAddOrderDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
