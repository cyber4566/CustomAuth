using AuthNZ.Orchestration.Implementation;
using AuthNZ.Orchestration.Interface;
using Cryptography.Orchestration.Implementation;
using Cryptography.Orchestration.Interface;
using Security.Services.Interface;

namespace CustomAuth.DI
{
    public class DI
    {

        public static void DIRegister(WebApplicationBuilder builder) {

            builder.Services.AddScoped<ICryptography, Crypt>();
            builder.Services.AddScoped<ISecurityOrhestration, SecurityOrhcestration>();
            builder.Services.AddScoped<ISecurityService, Security.Services.Implementation.SecurityService>();



        }


    }
}
