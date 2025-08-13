using AuthNZ.Model;
using AuthNZ.Orchestration.Implementation;
using Security.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthNZ.Orchestration.Interface
{
    public class SecurityOrhcestration : ISecurityOrhestration
    {

        private ISecurityService _securityService;


        public SecurityOrhcestration(ISecurityService securityService) { 
        
              _securityService = securityService;
        
        }


        
public int Authenticate(string Username, string Password)
        {
            List<Users> users = _securityService.getAllUsers();

            Users? found_user = users.Find(x =>x.UserName==Username & x.Password==Password);

            if (found_user == null) {

                return 0;
            
            
            }

            return found_user.UserID;
            
        }

public     bool Authorize(int UserID, string Roles)
        {
            List<Roles> roles = _securityService.getRoles();

            List<Roles> userRoles = roles.FindAll(x=>x.UserID==UserID);


            if (userRoles != null) {
                List<string> authorizedRoles = Roles.Split(";").ToList();
                foreach (string role in authorizedRoles) {

                    var found_role = userRoles.Find(x => x.RoleName == role);
                    if (found_role != null) {
                        return true;
                    }
                }
                 
            }

            return false;
        }
    }
}
