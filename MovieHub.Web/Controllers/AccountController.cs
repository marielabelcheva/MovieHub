using Microsoft.AspNetCore.Mvc;

namespace MovieHub.Web.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
