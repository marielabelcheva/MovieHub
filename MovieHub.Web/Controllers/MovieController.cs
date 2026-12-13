using Microsoft.AspNetCore.Mvc;

namespace MovieHub.Web.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
