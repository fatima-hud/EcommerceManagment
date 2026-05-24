using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Core.Models
{
    public class PermissionModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public ICollection<RoleModel> Roles {  get; set; }
    }
}
