using Microsoft.AspNetCore.Mvc;

using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.Cart.Request;
using EcommerceManagment.Application.Dto.Cart.Response;
using EcommerceManagment.Bases;
using EcommerceManagment.Extensions;
using EcommerceManagment.Infrastructure.Authentication;
using EcommerceManagment.Core.Enums;
using EcommerceManagment.Application.Dto.Category.Response;
using System.Security.Claims;

namespace EcommerceManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpPost]
        [HasPermission(Permission.AddToCart)]
        public async Task<ApiResult> AddAsync( RequestAddToCartDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult.Unauthorized();
            }
            var res = await _cartService.AddAsync(userId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult.Created(res.Message);
        }
        [HttpGet]
        [HasPermission(Permission.ReadOwnCart)]
        public async Task<ApiResult<List<ResponseGetCartDto>>> GetAllCartItemsAsync()
        {

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetCartDto>>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<List<ResponseGetCartDto>>.Unauthorized();
            }
            var res = await _cartService.GetAsync(userId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetCartDto>>.Ok(res.Value);
        }
        [HttpPut]
        [HasPermission(Permission.UpdateCartItem)]
        public async Task<ApiResult<ResponseGetCartItemDto>> UpdateAsync( RequestUpdateCartDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetCartItemDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseGetCartItemDto>.Unauthorized();
            }
            var res = await _cartService.UpdateAsync(userId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetCartItemDto>.Ok(res.Value);
        }
        [HasPermission(Permission.RemoveFromCart)]
        [HttpDelete]
        public async Task<ApiResult> DeleteAsync( Guid cartItemId)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult.Unauthorized();
            }
            var res = await _cartService.DeleteAsync(userId, cartItemId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult.Ok(res.Message);


        }


    }
}
