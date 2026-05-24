using Microsoft.AspNetCore.Mvc;
using EcommerceManagment.Bases;
using EcommerceManagment.Extensions;
using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.Category.Request;
using EcommerceManagment.Application.Dto.Category.Response;
using EcommerceManagment.Infrastructure.Authentication;
using EcommerceManagment.Core.Enums;
using EcommerceManagment.Application.Dto.Order.Response;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceManagment.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        //[HasPermission(Permission.CreateCategory)]
        [HasPermission(Permission.CreateCategory)]
        [HttpPost]
        public async Task<ApiResult<ResponseAddCategoryDto>> AddAsync( RequestAddCategoryDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseAddCategoryDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseAddCategoryDto>.Unauthorized();
            }
            var res = await _categoryService.AddAsync(userId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseAddCategoryDto>.Created(res.Value);
        }
        [HasPermission(Permission.ReadCategories)]
        [HttpGet]
        public async Task<ApiResult<ResponseGetCategoryDto>> GetAsync(Guid categoryId)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetCategoryDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseGetCategoryDto>.Unauthorized();
            }
            var res = await _categoryService.GetAsync(categoryId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetCategoryDto>.Ok(res.Value);

        }
        [HttpGet]
        [HasPermission(Permission.ReadCategories)]
        public async Task<ApiResult<List<ResponseGetCategoryDto>>> GetAllAsync()
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetCategoryDto>>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<List<ResponseGetCategoryDto>>.Unauthorized();
            }
            var res = await _categoryService.GetAllAsync();
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetCategoryDto>>.Ok(res.Value);
        }
        [HttpPut]
        [HasPermission(Permission.UpdateCategory)]
        public async Task<ApiResult<ResponseGetCategoryDto>> UpdateAsync( Guid categoryId, RequestAddCategoryDto request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetCategoryDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseGetCategoryDto>.Unauthorized();
            }
            var res = await _categoryService.UpdateAsync(userId, categoryId, request);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetCategoryDto>.Ok(res.Value);
        }
        [HttpDelete]
        [HasPermission(Permission.UpdateCategory)]
        public async Task<ApiResult> SoftDeleteAsync( Guid categoryId)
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
            var res = await _categoryService.SoftDeleteAsync(userId, categoryId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult.Ok();

        }

    }
}