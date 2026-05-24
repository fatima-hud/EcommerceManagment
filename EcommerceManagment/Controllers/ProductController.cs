using Microsoft.AspNetCore.Mvc;
using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.Product.Request;
using EcommerceManagment.Application.Dto.Product.Response;
using EcommerceManagment.Bases;
using EcommerceManagment.Extensions;
using EcommerceManagment.Infrastructure.Authentication;
using EcommerceManagment.Core.Enums;
using System.Security.Claims;

namespace EcommerceManagment.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        [HasPermission(Permission.CreateProduct)]
        public async Task<ApiResult<ResponseAddProductDto>> AddAsync(RequestAddProductDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseAddProductDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || ! Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseAddProductDto>.Unauthorized();
            }
            var res = await _productService.AddAsync(userId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseAddProductDto>.Created(res.Value);
        }
        [HttpGet]
        [HasPermission(Permission.BrowseProducts)]
        public async Task<ApiResult<ResponseGetProductDto>> GetAsync(Guid productId)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetProductDto>.BadRequest(errors);
            }
         
            var res = await _productService.GetAsync(productId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetProductDto>.Ok(res.Value);
        }
        [HttpGet]
        [HasPermission(Permission.BrowseProducts)]
        public async Task<ApiResult<List<ResponseGetProductDto>>> GetAllAsync()
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetProductDto>>.BadRequest(errors);
            }
         
            var res = await _productService.GetAllAsync();
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetProductDto>>.Ok(res.Value);
        }
        [HttpPut]
        [HasPermission(Permission.UpdateProduct)]
        public async Task<ApiResult<ResponseGetProductDto>> UpdateAsync( Guid productId, RequestUpdateProductDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetProductDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseGetProductDto>.Unauthorized();
            }
            var res = await _productService.UpdateAsync(userId, productId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetProductDto>.Ok(res.Value);

        }
        [HttpDelete]
        [HasPermission(Permission.SoftDeleteProduct)]
        public async Task<ApiResult> SoftDeleteAsync( Guid productId)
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
            var res = await _productService.SoftDeleteAsync(userId, productId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult.Ok("Deleted Successfuly");


        }


        [HttpGet]
        [HasPermission(Permission.BrowseProducts)]
        public async Task<ApiResult<List<ResponseGetProductDto>>> GetSearchProductsAsync(string? search, Guid? categoryId, decimal? minPrice, decimal? maxPrice, int pageNumber, int pageSize)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetProductDto>>.BadRequest(errors);
            }
          
            var res = await _productService.GetSearchProductsAsync(search, categoryId, minPrice, maxPrice, pageNumber, pageSize);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetProductDto>>.Ok(res.Value);
        }
    }
}
