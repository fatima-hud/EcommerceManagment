using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Infrastructure.Authentication
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public PermissionAuthorizationHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            string? userId=context.User.Claims.FirstOrDefault(x=>x.Type==ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userId, out Guid parsedMemberId)) {
                return;
            }
            using IServiceScope scope = _serviceScopeFactory.CreateScope();
            IPermissionService permissionService=scope.ServiceProvider.GetRequiredService<IPermissionService>();
            HashSet<string> permissions =await permissionService.GetPermissionsAsync(parsedMemberId);
            if (permissions.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
            }

        }
    }
}
