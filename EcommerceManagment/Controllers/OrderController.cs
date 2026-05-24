using Microsoft.AspNetCore.Mvc;
using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.Order.Response;
using EcommerceManagment.Bases;
using EcommerceManagment.Core.Enums;
using EcommerceManagment.Extensions;
using EcommerceManagment.Infrastructure.Authentication;
using EcommerceManagment.Application.Dto.Product.Response;
using System.Security.Claims;

namespace EcommerceManagment.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [HasPermission(Permission.CreateOrder)]
        public async Task<ApiResult<ResponseGetOrderDto>> AddOrder()
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetOrderDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<ResponseGetOrderDto>.Unauthorized();
            }
            var res = await _orderService.AddOrderAsync(userId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetOrderDto>.Created(res.Value);

        }

        [HttpGet]
        [HasPermission(Permission.ReadAllOrders)]
        public async Task<ApiResult<List<ResponseGetOrderDto>>> GetAllOrders()
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetOrderDto>>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<List<ResponseGetOrderDto>>.Unauthorized();
            }
            var res = await _orderService.GetAllOrdersAsync(userId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetOrderDto>>.Ok(res.Value);
        }

        [HttpGet]
        [HasPermission(Permission.ReadOwnOrderDetail)]
        public async Task<ApiResult<List<ResponseGetOrderDetailsDto>>> GetOrderDetails( Guid orderId)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetOrderDetailsDto>>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var userId))
            {
                return ApiResult<List<ResponseGetOrderDetailsDto>>.Unauthorized();
            }
            var res = await _orderService.GetOrderDetailsAsync(userId, orderId);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetOrderDetailsDto>>.Ok(res.Value);
        }
        [HttpGet]
        [HasPermission(Permission.ReadAllOrders)]
        public async Task<ApiResult<List<ResponseGetOrderDto>>> GetSearchOrders( Guid? customerId, OrderStatus? status, DateTime? fromDate, DateTime? endDate)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<List<ResponseGetOrderDto>>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var adminId))
            {
                return ApiResult<List<ResponseGetOrderDto>>.Unauthorized();
            }
            var res = await _orderService.GetSearchOrdersAsync(adminId, customerId, status, fromDate, endDate);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<List<ResponseGetOrderDto>>.Ok(res.Value);


        }
        [HttpGet]
        [HasPermission(Permission.UpdateOrderStatus)]
        public async Task<ApiResult<ResponseGetOrderDto>> UpdateStatusAsync( Guid orderId, OrderStatus orderStatus)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseGetOrderDto>.BadRequest(errors);
            }
            var Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(Id) || !Guid.TryParse(Id, out var adminId))
            {
                return ApiResult<ResponseGetOrderDto>.Unauthorized();
            }
            var res = await _orderService.UpdateStatusAsync(adminId, orderId, orderStatus);
            if (!res.IsSuccess)
            {
                return this.ToApiResult(res);
            }
            return ApiResult<ResponseGetOrderDto>.Ok(res.Value);
        }


    }
}
