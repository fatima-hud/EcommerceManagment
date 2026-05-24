using EcommerceManagment.Application.Dto.User.Request;
using EcommerceManagment.Application.Dto.User.Response;
using EcommerceManagment.Core.Results;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Application.Abstracts
{
    public interface IAuthService
    {
        Task<Result> RegisterAsync(RequestRegister request);
        Task<Result<ResponseLogIn>> LoginInAsync(RequestLogin request);
    }
}
