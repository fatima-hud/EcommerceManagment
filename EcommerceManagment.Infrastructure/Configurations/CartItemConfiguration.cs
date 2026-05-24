
using EcommerceManagment.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EcommerceManagment.Infrastructure.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItemModel>
    {
        public void Configure(EntityTypeBuilder<CartItemModel> builder)
        {
          
            builder.ToTable(e => e.HasCheckConstraint("Ck_CartItem_Quantity", "[Quantity] >0"));
            
        }
    }
}
