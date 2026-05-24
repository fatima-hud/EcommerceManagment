using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcommerceManagment.Core.Enums;

namespace EcommerceManagment.Infrastructure.Configurations
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermissionModel>
    {
        public void Configure(EntityTypeBuilder<RolePermissionModel> builder)
        {
            
            builder.ToTable("RolePermissions");
            builder.HasKey(x => new { x.RoleId, x.PermissionId });
         builder.HasData(
            
                Create(RoleModel.Admin, Permission.CreateCategory),
                Create(RoleModel.Admin, Permission.CreateProduct),
                 Create(RoleModel.Admin, Permission.UpdateProduct),
                Create(RoleModel.Admin, Permission.UpdateCategory),
                Create(RoleModel.Admin, Permission.ReadCategories),
                Create(RoleModel.Admin, Permission.ReadAllOrders),
                Create(RoleModel.Admin, Permission.UpdateOrderStatus),
                Create(RoleModel.Customer, Permission.BrowseProducts),
                Create(RoleModel.Customer, Permission.ReadOwnCart),
                Create(RoleModel.Customer, Permission.AddToCart),
                Create(RoleModel.Customer, Permission.UpdateCartItem),
                Create(RoleModel.Customer, Permission.RemoveFromCart),
                Create(RoleModel.Customer, Permission.CreateOrder),
                Create(RoleModel.Customer, Permission.ReadOwnOrders),
                Create(RoleModel.Customer, Permission.ReadOwnOrderDetail)

            );
        }

        private static RolePermissionModel Create(RoleModel role,Permission permission)
        {
            return new RolePermissionModel
            {
                RoleId = role.Id,
                PermissionId =(int) permission
            };
        }
    }
}
