using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class MovieGenreCsvRow
    {
        [CsvColumn("movie_id")]
        public string MovieId { get; set; } = string.Empty;

        [CsvColumn("genre_id")]
        public string GenreId { get; set; } = string.Empty;

    }
}
