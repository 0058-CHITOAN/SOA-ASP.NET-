using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Controllers
{
    [Route("api/[controller]")]
    public class HelloWorldController : Controller
    {
        [HttpGet]    
        
        public IActionResult Index()
        {
            return Content("HelloWorld ASP.NET Core Wed API");
        }
    }
}
