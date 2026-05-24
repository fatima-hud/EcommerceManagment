
using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;
namespace EcommerceManagment.Infrastructure.Abstracts
{
   public interface ICategoryRepository:IGenericRepositoryAsync<CategoryModel>
    {
        Task<bool>IsNameExistAsync(string name);
    }
}
