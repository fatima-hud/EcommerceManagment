using EcommerceManagment.Application.Abstracts;
using EcommerceManagment.Application.Dto.User.Request;
using EcommerceManagment.Application.Dto.User.Response;
using EcommerceManagment.Core.Results;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcommerceManagment.Core.Models;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using EcommerceManagment.Core.Helping;
using EcommerceManagment.Infrastructure.Abstracts;
using Microsoft.Extensions.Options;


namespace EcommerceManagment.Application.Implementations
{
    public class AuthService : IAuthService
    {


        private JwtSettings _jwtSettings { get; }
        private readonly IUserRepository _userRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IRoleRepository _roleRepository;

        public AuthService(IOptions<JwtSettings> jwtSettings, IUserRepository userRepository,IUserRoleRepository userRoleRepository,IRoleRepository roleRepository)
        {
            
          
            _jwtSettings= jwtSettings.Value;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            

        }

        public async Task<Result<ResponseLogIn>> LoginInAsync(RequestLogin request)
        {
            var user = await _userRepository.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return Result<ResponseLogIn>.UnAuthorized("الايميل او كلمة المرور غير صحيحة");
            }
          
            
            if (request.Password!=user.Password)
            {
                return Result<ResponseLogIn>.UnAuthorized("الايميل او كلمة المرور غير صحيحة");
            }
           
            var roles = await  _userRepository.GetRolesAsync(user);
           
            var token = await GetJWTToken(user);
            var res = new ResponseLogIn
            {
                AccessToken = token,
                GetRoles = roles
            };
            return Result<ResponseLogIn>.Success(res);
        }
      
        public async Task<Result> RegisterAsync(RequestRegister request)
        {
            var user = new UserModel
            {

                
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Password=request.Password,
                CreatedAt = DateTime.UtcNow
               
            };
            var trans = await _userRepository.BeginTransactionAsync();
            try
            {
               
                var existUser = await _userRepository.FindByEmailAsync(user.Email);
                if (existUser != null)
                {
                    return Result.BadRequest("البريد الإلكتروني موجود مسبقا");
                }
                await _userRepository.AddAsync(user);
                var roleCustomerId = await _roleRepository.GetRoleIdByName(RoleModel.Customer);

                var userRole = new UserRoleModel
                {
                    UserId = user.Id,
                    RoleId = roleCustomerId
                };

                await _userRoleRepository.AddAsync(userRole);
                await trans.CommitAsync();
                return Result.Success();
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                var error = ex.InnerException?.Message ?? ex.Message;
                throw new Exception(error);
            }
        }

        public async Task<string> GetJWTToken(UserModel user)
        {
            var claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));

            claims.Add(new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()));

            var roles = await _userRepository.GetRolesAsync(user);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _jwtSettings.AccessTokenExpireMinute),

                signingCredentials: new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
