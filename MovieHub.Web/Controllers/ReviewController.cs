using Microsoft.AspNetCore.Mvc;

namespace MovieHub.Web.Controllers
{
    public class ReviewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
