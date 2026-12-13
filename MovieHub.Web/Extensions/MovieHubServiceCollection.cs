using MovieHub.Core.Contracts;
using MovieHub.Core.Services;

namespace MovieHub.Web.Extensions
{
    public static class MovieHubServiceCollection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICrewService, CrewService>();
            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IHomeService, HomeService>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IReviewService, ReviewService>();

            return services;
        }
    }
}
