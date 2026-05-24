
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;
namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface ICartRepository : IGenericRepositoryAsync<CartModel>
    {
        Task<CartModel> GetCartByUserIdAsync(Guid customerId);
    }
}
