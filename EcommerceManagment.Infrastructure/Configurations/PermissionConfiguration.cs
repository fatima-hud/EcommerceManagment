using EcommerceManagment.Core.Enums;
using EcommerceManagment.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcommerceManagment.Infrastructure.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<PermissionModel>
    {
        public void Configure(EntityTypeBuilder<PermissionModel> builder)
        {
            builder.ToTable("Permission");
            builder.HasKey(x => x.Id);

            // إعداد العلاقة المتعددة إلى متعددة بشكل صريح وصحيح
            builder.HasMany(p => p.Roles)
                   .WithMany(r => r.Permissions)
                   .UsingEntity<RolePermissionModel>(
                        // 1. يربط الكلاس الوسيط بـ RoleModel (المعامل الأول يمثل الطرف الآخر)
                        j => j.HasOne<RoleModel>()
                              .WithMany()
                              .HasForeignKey(rp => rp.RoleId)
                              .OnDelete(DeleteBehavior.Cascade),

                        // 2. يربط الكلاس الوسيط بـ PermissionModel
                        j => j.HasOne<PermissionModel>()
                              .WithMany()
                              .HasForeignKey(rp => rp.PermissionId)
                              .OnDelete(DeleteBehavior.Restrict),

                        // 3. إعداد المفتاح المركب للجدول الوسيط نفسه
                        j =>
                        {
                            j.ToTable("RolePermissions"); // تحديد اسم الجدول بدقة
                            j.HasKey(rp => new { rp.RoleId, rp.PermissionId });
                        }
                   );

            // عمل Seeding للبيانات من الـ Enum
            IEnumerable<PermissionModel> permissions = Enum.GetValues<Permission>().Select(e =>
                new PermissionModel
                {
                    Id = (int)e,
                    Name = e.ToString()
                }
            );
            builder.HasData(permissions);
        }
    }
}