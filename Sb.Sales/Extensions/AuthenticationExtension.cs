using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

namespace Sb.Sales.Extensions
{
    public static class AuthenticationExtension
    {
        public static IServiceCollection AddAuthenticationHere(this IServiceCollection services,
            IConfiguration configuration)
        {
            /*Auth*/
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi( configuration.GetSection("Azure:Entra"))
                .EnableTokenAcquisitionToCallDownstreamApi()
                .AddInMemoryTokenCaches();

            return services;
        }
    }
};

