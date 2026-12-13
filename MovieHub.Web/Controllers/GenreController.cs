using Microsoft.AspNetCore.Mvc;

namespace MovieHub.Web.Controllers
{
    public class GenreController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
