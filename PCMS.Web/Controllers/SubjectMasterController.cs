using Microsoft.AspNetCore.Mvc;

namespace PCMS.Web.Controllers
{
    public class SubjectMasterController : Controller
    {
        public IActionResult SubjectDetails()
        {
            HttpContext.Session.SetString("UserID", "966");
            HttpContext.Session.SetString("collegID", "2");
            HttpContext.Session.SetString("collegname", "NIT");
            ViewBag.User = HttpContext.Session.GetString("UserID");
            ViewBag.College = HttpContext.Session.GetString("collegID"); ;
            Console.WriteLine("SubjectDetails called");
            return View();
        }
    }
}
