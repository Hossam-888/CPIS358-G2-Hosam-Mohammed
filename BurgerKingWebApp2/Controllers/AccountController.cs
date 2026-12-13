using Microsoft.AspNetCore.Mvc;

namespace BurgerKingWebApp2.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            ViewBag.sessionUserName = HttpContext.Session.GetString("username");
            return View();
        }
    }
}
