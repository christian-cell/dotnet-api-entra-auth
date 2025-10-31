namespace Sb.Sales.Application.Configurations
{
    public class GlobalConfiguration
    {
        public GlobalConfiguration(AzureConfiguration azure)
        {
            Azure = azure;
        }

        public AzureConfiguration Azure { get; set; }
        
        public class AzureConfiguration
        {
            public AzureConfiguration(EntraConfiguration entra)
            {
                Entra = entra;
            }

            public EntraConfiguration Entra { get; set; }

            public class EntraConfiguration
            {
                public EntraConfiguration(string clientId, string tenantId, string instance, string scopes,
                    string audience, string authorizationUrl, string tokenUrl)
                {
                    ClientId = clientId ?? throw new ArgumentNullException(nameof(clientId));
                    TenantId = tenantId ?? throw new ArgumentNullException(nameof(tenantId));
                    Instance = instance ?? throw new ArgumentNullException(nameof(instance));
                    Scopes = scopes ?? throw new ArgumentNullException(nameof(scopes));
                    Audience = audience ?? throw new ArgumentNullException(nameof(audience));
                    AuthorizationUrl = authorizationUrl ?? throw new ArgumentNullException(nameof(authorizationUrl));
                    TokenUrl = tokenUrl ?? throw new ArgumentNullException(nameof(tokenUrl));
                }

                public string ClientId { get; set; }
                public string TenantId { get; set; }
                public string Instance { get; set; }
                public string Scopes { get; set; }
                public string Audience { get; set; }
                public string AuthorizationUrl { get; set; }
                public string TokenUrl { get; set; }
            }
        }
        

    }
};

