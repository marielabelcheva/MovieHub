using Microsoft.AspNetCore.Mvc;
using MovieHub.Core.Contracts;

namespace MovieHub.Web.Controllers
{
    public class MovieController(IMovieService movieService) : Controller
    {
        private readonly IMovieService movieService = movieService;

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            var items = await this.movieService.GetAllMoviesAsync(page);

            this.movieService.Pager.Controller = "Movie";
            this.movieService.Pager.Action = "Index";
            ViewBag.Pager = this.movieService.Pager;

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid? movieId)
        {
            var model = await this.movieService.GetMovieDataAsync(movieId);
            return View(model);
        }
    }
}
