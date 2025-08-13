using AuthNZ.Orchestration.Implementation;
using Cryptography.Orchestration.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security.ActionFilter
{
    public class AuthRole : ActionFilterAttribute
    {
        public string? Role { get; set; }


        public override void OnActionExecuting(ActionExecutingContext context)
        {

            var username = context.HttpContext.Request.Headers["username"];
            var password = context.HttpContext.Request.Headers["password"];

            ICryptography? crypt = context.HttpContext.RequestServices.GetService(typeof(ICryptography)) as ICryptography;
            ISecurityOrhestration? security = context.HttpContext.RequestServices.GetService(typeof(ISecurityOrhestration)) as ISecurityOrhestration;

            if (crypt != null && !password.IsNullOrEmpty())
            {

                var encrypted_password = crypt.Encrypt(password);

                int userID = security.Authenticate(username, encrypted_password);

                if (userID == 0)
                {

                    context.Result = new UnauthorizedResult();
                }
                else {


                    if (security.Authorize(userID, Role))
                    {

                        return;
                    }
                    else { 
                    
                         context.Result = new UnauthorizedResult();
                    }
                
                }


            }
            else
            {


                context.Result = new UnauthorizedResult();

            }


        }




    }
}
