using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.CrewViewModels;

namespace MovieHub.Web.Controllers
{
    public class CrewController(ICrewService crewService) : Controller
    {
        private readonly ICrewService crewService = crewService;

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            try
            {
                var items = await this.crewService.GetAllCrewAsync(page);
                this.crewService.Pager.Controller = "Crew";
                this.crewService.Pager.Action = "Index";
                ViewBag.Pager = this.crewService.Pager;

                return View(items);
            }
            catch (Exception ex)
            {
                TempData["message"] = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchByRole(string? role, int page)
        {
            //TODO
            //Logic
            var items = 0;
            return View("Index", items);
        }


        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        //[Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Add(CrewViewModel viewModel)
        {
            try { await this.crewService.AddCrewAsync(viewModel); }
            catch (Exception ex) { TempData["message"] = ex.Message; }

            return RedirectToAction("Index");
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            try { await this.crewService.DeleteCrewAsync(id); }
            catch (Exception ex) { TempData["message"] = ex.Message; }

            return RedirectToAction("Index");
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AddMovieCrew(Guid? movieId)
        {
            //TODO
            return View();
        }

        [HttpPost]
        //[Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AddMovieCrew()
        {
            //TODO
            return View();
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteMovieCrew()
        {
            //TODO
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CrewData(Guid? id)
        {
            //TODO
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SearchByName(Guid? id)
        {
            //TODO 
            //Redirect to CrewData
            return View();
        }
        //method for section - movies
        //method for list with crew of a movie
        //edit
        //delete
        //deleteMovieRole

    }
}
