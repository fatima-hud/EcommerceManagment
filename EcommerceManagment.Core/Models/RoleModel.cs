using EcommerceManagment.Core.Enumeration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Diagnostics.Activity;

namespace EcommerceManagment.Core.Models
{
    public sealed class RoleModel : Enumeration<RoleModel>
    {
        public static readonly RoleModel Admin = new RoleModel(1, "Admin");
        public static readonly RoleModel Customer = new RoleModel(2, "Customer");
        private RoleModel(int id, string name) : base(id, name)
        {
        }
       public ICollection<PermissionModel> Permissions { get; set; }
        public ICollection<UserModel> Members { get; set; }

    }
}
