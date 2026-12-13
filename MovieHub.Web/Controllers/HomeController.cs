using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models;
using MovieHub.Core.Models.HomeViewModels;
using System.Diagnostics;

namespace MovieHub.Web.Controllers
{
    [Authorize]
    public class HomeController(ILogger<HomeController> logger, IHomeService homeService) : Controller
    {
        private readonly ILogger<HomeController> logger = logger;
        private readonly IHomeService homeService = homeService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            //return View();
            return RedirectToAction("Index", "Movie");
        }

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        [HttpGet]
        [Authorize(Policy = "GuestOrClientOnly")]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "GuestOrClientOnly")]
        public IActionResult ContactUs(ContactUsViewModel model)
        {
            if (!ModelState.IsValid) { return View(model); }

            this.homeService.ContactUs(model);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            //TODO - Shows the error in sweetAlert?!

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
