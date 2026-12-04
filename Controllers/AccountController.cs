using Microsoft.AspNetCore.Mvc;

namespace WePlay.Controllers
{
    // Nouf: ADDED - Account page that shows the cookie values (ASP.NET Part 6, slides 15-18)
    public class AccountController : Controller
    {
        // Nouf: CHANGED - read the session values and send them to the view (ASP.NET Part 3 updated, slide 35)
        public IActionResult Index()
        {
            // Cookies are sent by the browser with every request, so the view reads them directly.
            // Session data is stored on the server, so we must read it here using GetString.
            // Read the "id" value from the session and pass it to the view
            // sessionId and sessionUserName are just names we chose; they are created inside ViewBag
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            // Read the "username" value from the session and pass it to the view
            ViewBag.sessionUserName = HttpContext.Session.GetString("username");
            return View();
        }
    }
}