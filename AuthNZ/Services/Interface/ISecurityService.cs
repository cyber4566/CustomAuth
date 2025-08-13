using AuthNZ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security.Services.Interface
{
    public interface ISecurityService
    {
        public List<Users> getAllUsers();

        public List<Roles> getRoles();



    }
}
