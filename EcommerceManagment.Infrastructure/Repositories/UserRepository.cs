
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Abstracts;
using EcommerceManagment.Infrastructure.Context;
using EcommerceManagment.Infrastructure.InfrastructureBases;
using Microsoft.EntityFrameworkCore;

namespace EcommerceManagment.Infrastructure.Repositories
{
    public class UserRepository : GenericRepositoryAsync<UserModel>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task AddToRoleAsync(UserModel user, RoleModel role)
        {
           
        }

        public async Task<UserModel?> FindByEmailAsync(string email)
        {
            var user=await _dbContext.Users.FirstOrDefaultAsync(e=>e.Email==email);
            return user;
        }

        public async Task<List<string>> GetRolesAsync(UserModel user)
        {
            var roles = await _dbContext.UserRoles.Where(e => e.UserId == user.Id).Select(e=>e.RoleId).ToListAsync();
            var roleNames=roles.Select(roleId => _dbContext.Roles.FirstOrDefault(r => r.Id == roleId)?.Name).Where(name => name != null).ToList();
            return roleNames;
        }
    }
}
