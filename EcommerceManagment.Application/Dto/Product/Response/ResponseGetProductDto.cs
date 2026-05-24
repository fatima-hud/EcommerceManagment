
namespace EcommerceManagment.Application.Dto.Product.Response
{
    public class ResponseGetProductDto
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
       
    }
}
