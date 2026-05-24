using EcommerceManagment.Core.Models;
using EcommerceManagment.Infrastructure.InfrastructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Infrastructure.Abstracts
{
    public interface IUserRoleRepository:IGenericRepositoryAsync<UserRoleModel>
    {
    }
}
