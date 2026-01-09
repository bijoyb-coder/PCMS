using Microsoft.AspNetCore.Mvc;

namespace PCMS.Web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
