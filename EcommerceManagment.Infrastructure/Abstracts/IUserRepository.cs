
using Azure.Core;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface IUserRepository:IGenericRepositoryAsync<UserModel>
    {
        Task<UserModel> FindByEmailAsync(string email);
        Task<List<string>>GetRolesAsync(UserModel user);
        Task AddToRoleAsync(UserModel user, RoleModel role );
    }
}
