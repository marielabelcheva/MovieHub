using Microsoft.AspNetCore.Mvc;
using MovieHub.Core.Contracts;

namespace MovieHub.Web.Controllers
{
    public class ReviewController(IReviewService reviewService) : Controller
    {
        private readonly IReviewService reviewService = reviewService;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //var items = await this.reviewService.
            return View();
        }
    }
}
