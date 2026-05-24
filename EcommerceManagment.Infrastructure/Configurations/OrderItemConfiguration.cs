

using EcommerceManagment.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EcommerceManagment.Infrastructure.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemModel>
    {
        public void Configure(EntityTypeBuilder<OrderItemModel> builder)
        {
            builder.Property(e => e.UnitPrice).HasColumnType("decimal(8,2)");
            builder.ToTable(e => e.HasCheckConstraint("Ck_OrderItem_Quantity", "[Quantity] >0"));
        
        }
    }
}
