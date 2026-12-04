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

        // Nouf: ADDED - creates a cookie (ASP.NET Part 6, slide 12)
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

        // Nouf: ADDED - saves a value in the user's session (ASP.NET Part 3 updated, slide 33)
        public IActionResult SetSession(string key, string value)
        {
            // Set session value
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }

        // Nouf: CHANGED - added cookie and session lines inside Jouri's Index() (Part 6 slide 14 + Part 3 updated slide 34)
        public async Task<IActionResult> Index()
        {
            // Nouf: ADDED - create a session id, GUID = Globally Unique Identifier: a random code (Part 3 updated, slide 34)
            SetSession("id", Guid.NewGuid().ToString());

            // Nouf: ADDED - check if the user is authenticated (Part 6, slide 14)
            if (User.Identity.IsAuthenticated)
            {
                // Nouf: ADDED - user is logged in, save their username in a cookie (Part 6, slide 14)
                SetCookies("userName", User.Identity.Name);
                // Nouf: ADDED - create a session with the username (Part 3 updated, slide 34)
                SetSession("username", User.Identity.Name);
            }
            else
            {
                // Nouf: ADDED - user is not logged in, set a cookie with "guest" (Part 6, slide 14)
                SetCookies("userName", "guest");
                // Nouf: ADDED - create a session with "guest" (Part 3 updated, slide 34)
                SetSession("username", "guest");
            }

            // Nouf: ADDED - save the browser type in a cookie (Part 6, slide 14)
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());

            // Jouri's original line - kept so Home still shows the matches (Jouri's hand-off, page 5)
            return View(await _context.Match.ToListAsync());
        }
        // to get to about us page
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult Privacy()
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
