
using EcommerceManagment.Core.Enums;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface IOrderRepository : IGenericRepositoryAsync<OrderModel>
    {
        Task<List<OrderModel>> GetAllByUserAsync(Guid userId);
        Task<List<OrderModel>> GetSearchOrdersAsync( Guid? customerId, OrderStatus? status, DateTime? fromDate, DateTime? endDate);
    }
}
