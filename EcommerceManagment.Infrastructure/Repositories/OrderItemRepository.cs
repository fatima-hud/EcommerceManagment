

using Microsoft.EntityFrameworkCore;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Abstracts;
using EcommerceManagment.Infrastructure.Context;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Repositories
{
    public class OrderItemRepository : GenericRepositoryAsync<OrderItemModel>, IOrderItemRepository
    {
        public OrderItemRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<OrderItemModel>> GetOrderItemsAsync(Guid orderId)
        {
            var res = await _dbContext.OrderItems.Where(e => e.OrderId == orderId).ToListAsync();
            return res;
        }
    }
}
