using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class MovieGenreSeeder : OneTimeCsvSeeder<MovieGenreCsvRow, Movies_Genre>
    {
        public override int Order => 6;
        protected override string FileName => "movies_genres.csv";
        protected override Task<List<Movies_Genre>> MapAsync(ApplicationDbContext context, List<MovieGenreCsvRow> rows)
        {
            var movieGenres = new List<Movies_Genre>();
            foreach (var row in rows)
            {
                movieGenres.Add(new Movies_Genre
                {
                    MovieId = Guid.Parse(row.MovieId),
                    GenreId = Guid.Parse(row.GenreId)
                });
            }
            return Task.FromResult(movieGenres);
        }
    }
}
