using Microsoft.OpenApi.Models;
using Sb.Sales.Application.Configurations;

namespace Sb.Sales.Extensions
{
    public static class SwaggerExtension
    {
    public static void AddSwaggerHere(this IServiceCollection services, GlobalConfiguration globalConfiguration)
        {
            services.AddSwaggerGen(configuration =>
            {
                configuration.SwaggerDoc("v1", new OpenApiInfo { Title = "Sb.Sales API", Version = "v1" });
                configuration.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
                {
                    Description = "Azure AD",
                    Name = "Azure AD",
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        Implicit = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri(
                                string.Format(
                                    globalConfiguration.Azure.Entra.AuthorizationUrl,
                                    globalConfiguration.Azure.Entra.Instance,
                                    globalConfiguration.Azure.Entra.TenantId
                                )
                            ),
                            Scopes = new Dictionary<string, string>
                            {
                                { globalConfiguration.Azure.Entra.Scopes, "profile" }
                            }
                        }
                    }
                });

                configuration.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" }
                        },
                        new[] { "" }
                    }
                });
            });
        }

        public static void UseSwaggerHere(this WebApplication application, GlobalConfiguration globalConfiguration)
        {
            application.UseSwagger();
            application.UseSwaggerUI(config =>
            {
                config.SwaggerEndpoint("/swagger/v1/swagger.json", "Sb.Sales API V1");
                config.OAuthClientId(globalConfiguration.Azure.Entra.ClientId);
                config.OAuthScopeSeparator(" ");
            });
        }
    }
};

