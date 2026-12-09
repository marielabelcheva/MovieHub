using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<User>(options => 
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 5;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ICsvSeeder, CrewSeeder>();
builder.Services.AddScoped<ICsvSeeder, GenreSeeder>();
builder.Services.AddScoped<ICsvSeeder, MovieSeeder>();
builder.Services.AddScoped<ICsvSeeder, ImageSeeder>();
builder.Services.AddScoped<ICsvSeeder, MovieCrewSeeder>();
builder.Services.AddScoped<ICsvSeeder, MovieGenreSeeder>();

var app = builder.Build();

// Seed the database with initial data

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    // Прилага чакащи миграции преди сийдването
    await context.Database.MigrateAsync();

    // Път до папката с копираните CSV файлове
    string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data", "SeedFiles");

    var seeders = services.GetServices<ICsvSeeder>().OrderBy(s => s.Order);

    foreach (var seeder in seeders)
    {
        await seeder.SeedAsync(context, dataDirectory);
    }
}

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
