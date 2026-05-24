using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Models
{
    public class CartModel : BaseModel
    {
        public Guid CustomerId { get; set; }
        public UserModel Customer { get; set; }
        public ICollection<CartItemModel>? CartItems { get; set; }

    }
}

