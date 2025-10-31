using Sb.Sales.Application.Configurations;
using Sb.Sales.Extensions;

namespace Sb.Sales
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var globalConfigSection = new GlobalConfiguration(
                builder.Configuration.GetSection("Azure").Get<GlobalConfiguration.AzureConfiguration>() ?? throw new InvalidOperationException()
                ) { };
            
            builder.Services.AddSingleton(globalConfigSection);
            
            /*
             * Auth
             */
            builder.Services.AddAuthenticationHere(builder.Configuration);

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options => {options.SuppressModelStateInvalidFilter = true; });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerHere(globalConfigSection);

            var app = builder.Build();

            /*if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }*/
            
            app.UseSwaggerHere(globalConfigSection);

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}