using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class GenreCsvRow
    {
        [CsvColumn("id")]
        public string Id { get; set; } = string.Empty;

        [CsvColumn("genre")]
        public string? Name { get; set; }

    }
}
