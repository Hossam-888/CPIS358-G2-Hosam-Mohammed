using BurgerKingWebApp2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BurgerKingWebApp2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookies has been set.");
        }

        public IActionResult SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            // create a session id
            SetSession("id", Guid.NewGuid().ToString());
            // Check if the user is authenticated
            if (User.Identity.IsAuthenticated)
            {
                // User is logged in, get their username
                SetCookies("userName", User.Identity.Name);
                SetSession("username", User.Identity.Name);
            }
            else
            {
                // User is not logged in
                SetCookies("userName", "guest");
                SetSession("username", "guest");
            }
            // Get the browser type
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());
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
