

using Microsoft.EntityFrameworkCore;
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.Abstracts;
using EcommerceManagment.Infrastructure.Context;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepositoryAsync<CategoryModel>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> IsNameExistAsync(string name)
        {
            var res=await _dbContext.Categories.AnyAsync(e=>e.Name==name &&!e.IsDeleted);
            return res;

        }
    }
}
