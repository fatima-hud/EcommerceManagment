

using EcommerceManagment.Application.Dto.Product.Request;
using EcommerceManagment.Application.Dto.Product.Response;
using EcommerceManagment.Core.Results;

namespace EcommerceManagment.Application.Abstracts
{
    public interface IProductService
    {
        Task<Result<ResponseAddProductDto>> AddAsync(Guid userId,RequestAddProductDto request);
        Task<Result<ResponseGetProductDto>> UpdateAsync(Guid userId,Guid productId,RequestUpdateProductDto request);
        Task<Result> SoftDeleteAsync(Guid userId,Guid productId);
        Task<Result<ResponseGetProductDto>> GetAsync(Guid productId);
        Task<Result<List<ResponseGetProductDto>>> GetAllAsync();
        Task<Result<List<ResponseGetProductDto>>> GetSearchProductsAsync(string? search, Guid? categoryId, decimal? minPrice, decimal? maxPrice, int pageNumber, int pageSize);
    }
}
    