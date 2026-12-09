using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public interface ICsvSeeder
    {
        int Order { get; }
        Task SeedAsync(ApplicationDbContext context, string dataDirectory);
    }
}
