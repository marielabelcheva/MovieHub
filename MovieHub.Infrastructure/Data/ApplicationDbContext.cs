using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MovieHub.Infrastructure.Data.Configuration;
using MovieHub.Infrastructure.Data.Entities;

namespace MovieHub.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<User>(options)
    {
        public DbSet<Crew> Crew { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Movies_Crew> Movies_Crew { get; set; }
        public DbSet<Movies_Genre> Movies_Genres { get; set; }
        public DbSet<Watched_Movies> Watched_Movies { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new CrewConfiguration());
            builder.ApplyConfiguration(new  GenreConfiguration());
            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new MovieConfiguration());
            builder.ApplyConfiguration(new  ImageConfiguration());
            builder.ApplyConfiguration(new MoviesCrewConfiguration());
            builder.ApplyConfiguration(new MoviesGenreConfiguration());
            builder.ApplyConfiguration(new WatchedMoviesConfiguration());
            builder.ApplyConfiguration(new ReviewConfiguration());
            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UsersRolesConfiguration());


            base.OnModelCreating(builder);
        }
    }
}
