using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.MovieViewModels;

namespace MovieHub.Web.Controllers
{
    public class MovieController(IMovieService movieService, IGenreService genreService) : Controller
    {
        private readonly IMovieService movieService = movieService;
        private readonly IGenreService genreService = genreService;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery][Bind(Prefix = "Filters")] FilterMovieViewModel filter, int page = 1)
        {
            var model = new MovieIndexViewModel
            {
                Filters = filter ??= new FilterMovieViewModel(),
                Movies = await this.movieService.GetByFiltersAsync(filter, page)
            };

            this.movieService.Pager.Controller = "Movie";
            this.movieService.Pager.Action = "Index";
            ViewBag.Pager = this.movieService.Pager;

            var genres = await this.genreService.GetAllGenresAsync();
            ViewBag.Genres = genres.Select(g => new SelectListItem 
                { 
                    Value = g.Id.ToString(),
                    Text = g.Name
                }).ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid? movieId)
        {
            var model = await this.movieService.GetMovieDataAsync(movieId);
            return View(model);
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(MovieDataViewModel viewModel)
        {
            try { await this.movieService.AddMovieAsync(viewModel); }
            catch(Exception ex) { TempData["message"] = ex.Message; }

            return RedirectToAction("Index");
        }
    }
}
