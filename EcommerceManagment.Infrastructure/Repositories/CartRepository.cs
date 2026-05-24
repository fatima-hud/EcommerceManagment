

using Microsoft.EntityFrameworkCore;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Abstracts;
using EcommerceManagment.Infrastructure.Context;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Repositories
{
    public class CartRepository : GenericRepositoryAsync<CartModel>, ICartRepository
    {
        public CartRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<CartModel> GetCartByUserIdAsync(Guid customerId)
        {
            var res=await _dbContext.Carts.FirstOrDefaultAsync(e=>e.CustomerId==customerId);
            return res;
        }

    }
}
