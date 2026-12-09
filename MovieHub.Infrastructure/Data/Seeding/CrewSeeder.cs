using MovieHub.Infrastructure.Data.Entities;
using MovieHub.Infrastructure.Data.Seeding.Rows;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public class CrewSeeder : OneTimeCsvSeeder<CrewCsvRow, Crew>
    {
        public override int Order => 1;
        protected override string FileName => "crew.csv";

        protected override Task<List<Crew>> MapAsync(ApplicationDbContext context, List<CrewCsvRow> rows)
        {
            var crews = new List<Crew>();
            foreach (var row in rows)
            {
                crews.Add(new Crew
                {
                    Id = Guid.Parse(row.Id),
                    Name = row.Name,
                    Jobs = row.Jobs?.Split(',').Select(job => job.Trim()).ToHashSet() ?? new HashSet<string>(),
                    ImageUrl = row.Picture?.Trim()
                });
            }
            return Task.FromResult(crews);
        }
    }
}
