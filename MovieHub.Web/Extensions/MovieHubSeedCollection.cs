using Microsoft.EntityFrameworkCore;
using MovieHub.Infrastructure.Data;
using MovieHub.Infrastructure.Data.Seeding;

namespace MovieHub.Web.Extensions
{
    public static class MovieHubSeedCollection
    {
        public static IServiceCollection AddApplicationSeedServices(this IServiceCollection services)
        {
            services.AddScoped<ICsvSeeder, CrewSeeder>();
            services.AddScoped<ICsvSeeder, GenreSeeder>();
            services.AddScoped<ICsvSeeder, MovieSeeder>();
            services.AddScoped<ICsvSeeder, ImageSeeder>();
            services.AddScoped<ICsvSeeder, MovieCrewSeeder>();
            services.AddScoped<ICsvSeeder, MovieGenreSeeder>();

            return services;
        }

        public async static Task SeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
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
    }
}
