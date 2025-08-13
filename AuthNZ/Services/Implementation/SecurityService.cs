using AuthNZ.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Security.Services.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace Security.Services.Implementation
{
    public class SecurityService : ISecurityService
    {
        private string? CacheUsersKey="Users";
        private string? CacheRolesKey="Roles";
        private IConfiguration _config;

        public SecurityService(IConfiguration config) {
        
             _config = config;
        
        }

        

        public List<Users> getAllUsers()
        {
            ObjectCache cache = MemoryCache.Default;
            Object cachedUsers = cache.Get(CacheUsersKey);


            if ( cachedUsers == null) {

                List <Users> Users = new List<Users>();

                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("ConnectionStringAuthNZ"))) { 
                
                      
                      List<Users> users = con.Query<Users>("SELECT * FROM Users").ToList();
                    Users = users;
                }

                DateTimeOffset offset = DateTimeOffset.Now.AddHours(1);
                cache.Add(CacheUsersKey,Users,offset);

                return Users;
            }
            else
            {
                return (List<Users>)cachedUsers;
            }



        }

        public List<Roles> getRoles()
        {
            ObjectCache cache = MemoryCache.Default;
            Object cachedRoles = cache.Get(CacheRolesKey);
            if (cachedRoles == null)
            {

                List<Roles> Roles = new List<Roles>();

                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("ConnectionStringAuthNZ")))
                {
                    DynamicParameters dynamicParameters = new DynamicParameters();

                    dynamicParameters.Add("@UserID");

                    List<Roles> roles = con.Query<Roles>("SELECT UserID,RoleName FROM UserRoles u join Roles r on r.RoleID = u.RoleID").ToList();
                    Roles = roles;
                }

                DateTimeOffset offset = DateTime.Now.AddHours(1);
                cache.Add(CacheRolesKey, Roles, offset);
                return Roles;
            }
            else
            {
                return (List<Roles>)cachedRoles;
            }


        }
    }
}
