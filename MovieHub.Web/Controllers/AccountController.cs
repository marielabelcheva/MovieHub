using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieHub.Core.Contracts;
using MovieHub.Core.Models.AccountViewModels;
using MovieHub.Core.Models.Pagination;
using MovieHub.Core.Models.UserViewModels;
using MovieHub.Infrastructure.Data.Entities;

namespace MovieHub.Web.Controllers
{
    [Authorize]
    public class AccountController(IUserService userService, IImageService imageService,
        UserManager<User> userManager, SignInManager<User> signInManager) : Controller
    {
        private readonly UserManager<User> userManager = userManager;
        private readonly SignInManager<User> signInManager = signInManager;
        private readonly IUserService userService = userService;
        private readonly IImageService imageService = imageService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User?.Identity?.IsAuthenticated ?? false) { return RedirectToAction("Index", "Home"); }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) { return View(model); }

            User user = new User()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email
            };

            if (model.ProfilePicture != null)
            {
                user.ProfilePictureUrl = await this.imageService.UploadImageAsync(model.ProfilePicture, "images", user);
            }

            var result = await this.userManager.CreateAsync(user, model.Password!);
            //await this.userManager.AddClaimAsync(user, new System.Security.Claims.Claim("Id", user.Id));
            await userManager.AddToRoleAsync(user, "Client");

            if (result.Succeeded) 
            {
                await signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors) { ModelState.AddModelError(error.Code, error.Description); }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User?.Identity?.IsAuthenticated ?? false) { return RedirectToAction("Index", "Home"); }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) { return View(model); }

            User? user = await this.userManager.FindByEmailAsync(model.Email!);

            if (user != null)
            {
                var result = await this.signInManager.PasswordSignInAsync(user, model.Password!, false, false);

                if (result.Succeeded) { return RedirectToAction("Index", "Home"); }
            }

            ModelState.AddModelError("", "Invalid login!");
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var result = await this.userService.GetAllUsersAsync();

            return View(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Delete(string id)
        {
            await this.userService.DeleteUserAsync(id);

            TempData["SuccessMessage"] = "Profile successfully deleted.";
            return this.User.IsInRole("Administrator") ? RedirectToAction("Index") : RedirectToAction("Index", "Home");
        }

        [HttpGet]
        //[Authorize]
        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            var user = await this.userService.GetUserByIdAsync(id);

            return View(user);
        }

        [HttpGet]
        //[Authorize]
        [AllowAnonymous]
        public async Task<IActionResult> Update(string id)
        {
            var user = await this.userService.GetUserByIdAsync(id);

            return View(user);
        }

        [HttpPost]
        //[Authorize]
        [AllowAnonymous]
        public async Task<IActionResult> Update(UserViewModel viewModel)
        {
            try
            {
                await this.userService.UpdateUserAsync(viewModel);
                TempData["SuccessMessage"] = "Account updated successfully";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Details", viewModel.Id);
        }
        //update password
    }
}
