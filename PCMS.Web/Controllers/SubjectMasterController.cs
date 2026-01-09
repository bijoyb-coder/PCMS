using Microsoft.AspNetCore.Mvc;

namespace PCMS.Web.Controllers
{
    public class SubjectMasterController : Controller
    {
        //public IActionResult SubjectDetails()
        //{
        //    HttpContext.Session.SetString("UserID", "966");
        //    HttpContext.Session.SetString("collegID", "2");
        //    HttpContext.Session.SetString("collegname", "NIT");
        //    ViewBag.User = HttpContext.Session.GetString("UserID");
        //    ViewBag.College = HttpContext.Session.GetString("collegID"); ;
        //    Console.WriteLine("SubjectDetails called");
        //    return View();
        //}


        public IActionResult SubjectDetails(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                var result = TokenHelper.ValidateToken(token);
                if (result != null)
                {
                    // Save values into session
                    HttpContext.Session.SetString("UserID", result.Value.UserId);
                    HttpContext.Session.SetString("CollegeID", result.Value.CollegeId);
                    

                    // Also send to View
                    ViewBag.User = result.Value.UserId;
                    ViewBag.College = result.Value.CollegeId;
                   

                    return View();
                }
                else
                {
                    // invalid token
                    return Unauthorized("Invalid or expired token");
                }
            }

            // token not supplied
            return Unauthorized("Token is required");
        }
    }
}
