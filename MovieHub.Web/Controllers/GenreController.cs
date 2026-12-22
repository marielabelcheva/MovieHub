using Microsoft.AspNetCore.Mvc;
using MovieHub.Core.Contracts;
using MovieHub.Core.Services;

namespace MovieHub.Web.Controllers
{
    public class GenreController(IGenreService genreService) : Controller
    {
        private readonly IGenreService genreService = genreService;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await this.genreService.GetAllGenresAsync();
            return View(items);
        }

        
    }
}
