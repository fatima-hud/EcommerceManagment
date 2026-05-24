using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Models
{
    public class UserModel : BaseModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => FirstName + " " + LastName;
        public string Email { get; set; }
        public string Password { get; set; }    
     
        public CartModel Cart { get; set; }
        public ICollection<OrderModel> Orders { get; set; }
        public ICollection<RoleModel> Roles { get; set; }
       
    }
}
