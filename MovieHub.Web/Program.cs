using CloudinaryDotNet;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Web.Extensions;

namespace MovieHub.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<User>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequiredLength = 5;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
            builder.Services.AddApplicationPolicies();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/User/Login";
                options.LogoutPath = "/User/Logout";
            });

            builder.Services.AddApplicationSeedServices();
            builder.Services.AddApplicationServices();

            ConfigureCloudaryService(builder.Services, builder.Configuration);

            builder.Services.AddResponseCaching();

            var app = builder.Build();

            // Seed the database with initial data
            await app.SeedDatabaseAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            //app.UseCores(); - predpazvane ot ataki; ako използвам примерно дизайн ор реакт приложение - задължително е да го има, за да се свържат приложенията

            //app.UseAutentication()

            app.UseAuthorization();

            app.MapStaticAssets();

            //add custom routes here
            //see info about regex in routes - it coud be useful

            //minimal API - latest tendens
            //app.MapGet(...)
            //app.Post

            //za smqna na route na controller ili action or controller
            //atribut [Route("Custom")] na action
            //nqma ogranichenie za route-ovete

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages()
               .WithStaticAssets();

            await app.RunAsync();
        }

        private static void ConfigureCloudaryService(IServiceCollection services, IConfiguration configuration)
        {
            var cloudName = configuration.GetValue<string>("CloudinarySettings:CloudName");
            var apiKey = configuration.GetValue<string>("CloudinarySettings:ApiKey");
            var apiSecret = configuration.GetValue<string>("CloudinarySettings:ApiSecret");

            if (new[] { cloudName, apiKey, apiSecret }.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException("Please specify your Cloudinary account Information");
            }

            services.AddSingleton(new Cloudinary(new Account(cloudName, apiKey, apiSecret)));
        }
    }
}
