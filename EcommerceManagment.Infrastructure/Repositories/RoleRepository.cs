using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Abstracts;
using EcommerceManagment.Infrastructure.Context;
using EcommerceManagment.Infrastructure.InfrastructureBases;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Infrastructure.Repositories
{
    public class RoleRepository : GenericRepositoryAsync<RoleModel>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<int> GetRoleIdByName(RoleModel requestRole)
        {
            var role = await _dbContext.Roles.FirstOrDefaultAsync(e => e.Name ==requestRole.Name );
            return role.Id;
        }
    }
}
