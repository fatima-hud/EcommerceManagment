using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;
namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface ICartItemRepository : IGenericRepositoryAsync<CartItemModel>
    {
        Task<List<CartItemModel>> GetAllAsync(Guid cartId);
        Task<CartItemModel> CheckItemExistAsync(Guid cartId, Guid productId);
    }
}
