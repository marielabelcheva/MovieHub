using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class CrewCsvRow
    {
        [CsvColumn("id")]
        public string Id { get; set; } = string.Empty;

        [CsvColumn("name")]
        public string? Name { get; set; }

        [CsvColumn("job")]
        public string? Jobs { get; set; }

        [CsvColumn("picture", Optional = true)]
        public string? Picture { get; set; }

    }
}
