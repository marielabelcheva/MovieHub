using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class ImageCsvRow
    {
        [CsvColumn("movie_id")]
        public string MovieId { get; set; } = string.Empty;

        [CsvColumn("image_url")]
        public string? Urls { get; set; }

    }
}
