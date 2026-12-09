using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class MovieCrewCsvRow
    {
        [CsvColumn("movie_id")]
        public string MovieId { get; set; } = string.Empty;

        [CsvColumn("crew_id")]
        public string CrewId { get; set; } = string.Empty;

        [CsvColumn("role")]
        public string? Role { get; set; }

    }
}
