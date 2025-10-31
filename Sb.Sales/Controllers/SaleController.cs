using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sb.Sales.Models.Constants;

namespace Sb.Sales.Controllers
{
    [ApiController]
    [Route("api/sales")]
    public class SaleController
    {
        public SaleController(){
        }

        [HttpGet("greet-admin")]
        [Authorize(Roles = RoleConstant.Admin)]
        public string GreetAdmin()
        {
            return "Hello, Admin!";
        }
        
        [HttpGet("greet-contributor")]
        [Authorize(Roles = RoleConstant.Contributor)]
        public string GreetContributor()
        {
            return "Hello, Contributor!";
        }
    }
};

