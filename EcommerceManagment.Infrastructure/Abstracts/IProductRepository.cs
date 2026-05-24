

using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;

namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface IProductRepository:IGenericRepositoryAsync<ProductModel>
    {
        Task<List<ProductModel>> GetSearchProductsAsync(string? search,Guid? categoryId,decimal? minPrice,decimal? maxPrice,int pageNumber,int pageSize);
    }
}
