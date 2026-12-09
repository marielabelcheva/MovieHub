using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class MovieCrewSeeder : OneTimeCsvSeeder<MovieCrewCsvRow, Movies_Crew>
    {
        public override int Order => 5;
        protected override string FileName => "movie_crew.csv";
        protected override Task<List<Movies_Crew>> MapAsync(ApplicationDbContext context, List<Rows.MovieCrewCsvRow> rows)
        {
            var movieCrews = new List<Movies_Crew>();
            foreach (var row in rows)
            {
                movieCrews.Add(new Movies_Crew
                {
                    MovieId = Guid.Parse(row.MovieId),
                    CrewId = Guid.Parse(row.CrewId),
                    CrewRole = row.Role?.Trim()
                });
            }
            return Task.FromResult(movieCrews);
        }
    }
}
