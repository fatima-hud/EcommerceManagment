using EcommerceManagment.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Models
{
    public class OrderModel : BaseModel
    {
        public Guid CustomerId { get; set; }
        public UserModel Customer { get; set; }

        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public ICollection<OrderItemModel> OrderItems { get; set; }
    }
}
