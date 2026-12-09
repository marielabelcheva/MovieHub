using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class ImageSeeder : OneTimeCsvSeeder<ImageCsvRow, Image>
    {
        public override int Order => 4;
        protected override string FileName => "movie_images.csv";

        protected override Task<List<Image>> MapAsync(ApplicationDbContext context, List<ImageCsvRow> rows)
        {
            var images = new List<Image>();
            foreach (var row in rows)
            {
                foreach (var url in row.Urls?.Split(',').Select(s => s.Trim()) ?? [])
                {
                    images.Add(new Image
                    {
                        Id = Guid.NewGuid(),
                        URL = url,
                        MovieId = Guid.Parse(row.MovieId)
                    });
                }
            }
            return Task.FromResult(images);
        }
    }
}
