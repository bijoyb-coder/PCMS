using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;


namespace PCMS.Web.Controllers
{

    public class SubjectMasterController : Controller
    {
        //public IActionResult SubjectDetails()
        //{
        //    HttpContext.Session.SetString("UserID", "500");
        //    HttpContext.Session.SetString("CollegeID", "2");
        //    HttpContext.Session.SetString("collegname", "NIT");
        //    ViewBag.User = HttpContext.Session.GetString("UserID");
        //    ViewBag.College = HttpContext.Session.GetString("CollegeID"); ;
        //    Console.WriteLine("SubjectDetails called");

        //    return View();
        //}

        [HttpPost("~/[controller]/[action]")]
        public IActionResult ReceiveToken(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                var result = TokenHelper.ValidateToken(token);

                if (result != null)
                {
                    // store session values
                    HttpContext.Session.SetString("UserID", result.Value.UserId);
                    HttpContext.Session.SetString("CollegeID", result.Value.CollegeId);

                    // Redirect to SubjectDetails page
                    return RedirectToAction("SubjectDetails");
                }
            }

            return Unauthorized("Invalid or expired token");
        }

        [HttpGet("SubjectDetails")]
        public IActionResult SubjectDetails()
        {
            var userId = HttpContext.Session.GetString("UserID");
            var collegeId = HttpContext.Session.GetString("CollegeID");

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(collegeId))
            {
                ViewBag.User = userId;
                ViewBag.College = collegeId;
                return View();
            }

            return Unauthorized("Session expired or invalid access");
        }
    }
}
