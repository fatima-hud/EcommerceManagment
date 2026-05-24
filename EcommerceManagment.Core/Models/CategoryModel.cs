using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Models
{
    public class CategoryModel : BaseModel
    {
        public string Name { get; set; }
        public ICollection<ProductModel> Products { get; set; }
    }
}
