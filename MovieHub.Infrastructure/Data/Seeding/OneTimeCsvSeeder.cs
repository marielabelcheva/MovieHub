using CsvHelper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding
{
    public abstract class OneTimeCsvSeeder<TRow, TEntity> : ICsvSeeder where TEntity : class
    {
        public abstract int Order { get; }
        protected abstract string FileName { get; }

        public async Task SeedAsync(ApplicationDbContext context, string dataDirectory)
        {
            var dbSet = context.Set<TEntity>();

            if (await dbSet.AnyAsync()) { return; }

            string filePath = Path.Combine(dataDirectory, FileName);
            if (!File.Exists(filePath)) { return; }

            var options = new CsvReaderOptions
            {
                FormatProvider = CultureInfo.InvariantCulture,
                TrimWhitespace = true
            };

            using var csv = CsvReader.FromFile(filePath, options);

            var rows = csv.GetRecords<TRow>().ToList();
            if (rows.Count == 0) { return; }

            var entities = await MapAsync(context,rows);
            if (entities.Count == 0) { return; }

            await dbSet.AddRangeAsync(entities);
            await context.SaveChangesAsync();
        }

        protected abstract Task<List<TEntity>> MapAsync(ApplicationDbContext context, List<TRow> rows);
    }
}
