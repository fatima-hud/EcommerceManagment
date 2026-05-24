
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;
namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface IOrderItemRepository:IGenericRepositoryAsync<OrderItemModel>
    {
        Task<List<OrderItemModel>> GetOrderItemsAsync(Guid orderId);
    }
}
