

using EcommerceManagment.Application.Dto.Cart.Request;
using EcommerceManagment.Application.Dto.Cart.Response;
using EcommerceManagment.Core.Results;

namespace EcommerceManagment.Application.Abstracts
{
    public interface ICartService
    {
        Task<Result> AddAsync(Guid userId,RequestAddToCartDto request);
        Task<Result<ResponseGetCartItemDto>> UpdateAsync(Guid userId,RequestUpdateCartDto request);
        Task<Result> DeleteAsync(Guid userId,Guid cartItemId);
        Task<Result<List<ResponseGetCartDto>>> GetAsync(Guid userId);
        
    }
}
