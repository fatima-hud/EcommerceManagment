

namespace EcommerceManagment.Application.Dto.Product.Request
{
    public class RequestUpdateProductDto
    {
      
        public string? Name { get; set; }
        
        public string? Description { get; set; }
       
        public int? StockQuantity { get; set; }
      
        public decimal? Price { get; set; }
        
        public Guid? CategoryId { get; set; }
    }
}
