using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class MovieSeeder : OneTimeCsvSeeder<MovieCsvRow, Movie>
    {
        public override int Order => 3;
        protected override string FileName => "movies.csv";
        protected override Task<List<Movie>> MapAsync(ApplicationDbContext context, List<MovieCsvRow> rows)
        {
            var movies = new List<Movie>();
            foreach (var row in rows)
            {
                movies.Add(new Movie
                {
                    Id = Guid.Parse(row.Id),
                    Title = row.Title?.Trim(),
                    ReleaseDate = DateTime.TryParseExact(row.ReleaseDate?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var releaseDate) ? releaseDate : default,
                    DurationInMinutes = int.TryParse(row.Runtime, out var runtime) ? runtime : default,
                    OriginalLanguage = row.OriginalLanguage?.Trim(),
                    Description = row.Overview?.Trim(),
                    Tagline = row.Tagline?.Trim(),
                    ProductionCompanies = row.Companies?.Split(',').Select(s => s.Trim()).ToHashSet() ?? new HashSet<string>(),
                    Countries = row.Countries?.Split(',').Select(s => s.Trim()).ToHashSet() ?? new HashSet  <string>(),
                    AverageRanting = double.TryParse(row.Rating, out var rating) ? rating : default,
                    Votes = int.TryParse(row.Votes, out var votes) ? votes : default,
                    PosterUrl = row.Thumbnail?.Trim(),
                    Certification = row.Certification?.Trim()
                });
            }
            return Task.FromResult(movies);
        }
    }
}
