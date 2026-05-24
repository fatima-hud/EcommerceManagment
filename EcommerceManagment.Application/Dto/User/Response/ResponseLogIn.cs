using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceManagment.Application.Dto.User.Response
{
   public  class ResponseLogIn
    {
        public List<string> GetRoles { get; set; }
        public string AccessToken { get; set; }
    }
}
