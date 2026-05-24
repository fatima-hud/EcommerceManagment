using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcommerceManagment.Core.Models;

namespace EcommerceManagment.Infrastructure.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<RoleModel>
    {
        public void Configure(EntityTypeBuilder<RoleModel> builder)
        {
             builder.ToTable("Role");
             builder.HasKey(x => x.Id);

            builder.HasMany(r => r.Members)
                    .WithMany(u => u.Roles)
                    .UsingEntity<UserRoleModel>(
                         // ربط الجدول الوسيط بجدول المستخدمين
                         j => j.HasOne<UserModel>().WithMany().HasForeignKey(ur => ur.UserId),
                         // ربط الجدول الوسيط بجدول الأدوار
                         j => j.HasOne<RoleModel>().WithMany().HasForeignKey(ur => ur.RoleId),
                         // تحديد اسم الجدول بدقة ليطابق قاعدة البيانات
                         j =>
                         {
                             j.ToTable("UserRoles"); // تأكد أن الاسم يطابق الاسم في قاعدة بياناتك (غالباً الجمع)
                             j.HasKey(ur => new { ur.UserId, ur.RoleId });
                         }
                    );
            var seedData = RoleModel.GetValues()
        .Select(role => new
        {
            Id = role.Id,
            Name = role.Name
        })
        .ToArray();

            builder.HasData(seedData);
           // builder.HasData(RoleModel.GetValues);
        }
    }
}
