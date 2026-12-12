using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WePlay.Models;

using WePlay.Data;
using Microsoft.EntityFrameworkCore;

namespace WePlay.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger,
                              ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Nouf: creates a cookie 
        public IActionResult SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),   // Cookie expires in 15 days
                HttpOnly = true,                      // Prevent JavaScript access to the cookies
                Secure = true,                        // Use Secure flag (HTTPS)
                SameSite = SameSiteMode.Strict        // Prevent CSRF attacks
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookies has been set.");
        }

        // Nouf: saves a value in the user's session 
        public IActionResult SetSession(string key, string value)
        {
            // Set session value
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }

        // Nouf: added cookie and session lines inside Jouri's Index() 
        public async Task<IActionResult> Index()
        {
            // Nouf: create a session id, GUID 
            SetSession("id", Guid.NewGuid().ToString());

            // Nouf: check if the user is authenticated 
            // Nouf: also check that Identity and Name are not null, so C# does not show a null warning
            if (User.Identity != null && User.Identity.IsAuthenticated && User.Identity.Name != null)
            {
                // Nouf:  user is logged in, save their username in a cookie
                SetCookies("userName", User.Identity.Name);
                // Nouf: create a session with the username 
                SetSession("username", User.Identity.Name);
            }
            else
            {
                // Nouf: user is not logged in, set a cookie with "guest" 
                SetCookies("userName", "guest");
                // Nouf:  create a session with "guest"
                SetSession("username", "guest");
            }

            // Nouf: save the browser type in a cookie 
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());


            return View(await _context.Match.ToListAsync());
        }
        // to get to about us page
        public IActionResult AboutUs()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}