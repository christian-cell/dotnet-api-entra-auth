using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sb.Sales.Models.Constants;

namespace Sb.Sales.Controllers
{
    [ApiController]
    [Route("api/readers")]
    [Authorize(Roles= RoleConstant.Reader)]
    public class ReaderController
    {
        public ReaderController()
        {
        }

        [HttpGet("greet-reader")]
        public string GreetReader()
        {
            return "hello reader!";
        }
    }
};

