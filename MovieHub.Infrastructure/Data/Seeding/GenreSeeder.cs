using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class GenreSeeder : OneTimeCsvSeeder<GenreCsvRow, Genre>
    {
        public override int Order => 2;
        protected override string FileName => "genres.csv";

        protected override Task<List<Genre>> MapAsync(ApplicationDbContext context, List<GenreCsvRow> rows)
        {
            var genres = new List<Genre>();
            foreach (var row in rows)
            {
                genres.Add(new Genre
                {
                    Id = Guid.Parse(row.Id),
                    Name = row.Name?.Trim()
                });
            }
            return Task.FromResult(genres);
        }
    }
}
