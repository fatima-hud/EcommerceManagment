
using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.User.Request;
using EcommerceManagment.Application.Dto.User.Response;
using EcommerceManagment.Bases;
using EcommerceManagment.Extensions;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;


namespace EcommerceManagment.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<ApiResult> Register([FromBody] RequestRegister request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult.BadRequest(errors);

            }
            var addNewUser = await _authService.RegisterAsync(request);
            if (!addNewUser.IsSuccess)
            {
                return this.ToApiResult(addNewUser);
            }

            return ApiResult.Created();


        }

        [HttpPost]
        public async Task<ApiResult<ResponseLogIn>> Login([FromBody] RequestLogin request)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return ApiResult<ResponseLogIn>.BadRequest(errors);

            }
            var log = await _authService.LoginInAsync(request);
            if (!log.IsSuccess)
            {
                return this.ToApiResult(log);
            }

            return this.ToApiResult(log);




        }


    }
}
