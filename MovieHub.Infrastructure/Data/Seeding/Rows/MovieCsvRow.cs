using CsvHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Seeding.Rows
{
    [CsvRecord]
    public partial class MovieCsvRow
    {
        [CsvColumn("id")]
        public string Id { get; set; } = string.Empty;

        [CsvColumn("title")]
        public string? Title { get; set; }

        [CsvColumn("release_date")]
        public string? ReleaseDate { get; set; }

        [CsvColumn("runtime")]
        public string? Runtime { get; set; }

        [CsvColumn("original_language")]
        public string? OriginalLanguage { get; set; }

        [CsvColumn("overview")]
        public string? Overview { get; set; }

        [CsvColumn("tagline", Optional = true)]
        public string? Tagline { get; set; }

        [CsvColumn("production_companies")]
        public string? Companies { get; set; }

        [CsvColumn("production_countries")]
        public string? Countries { get; set; }

        [CsvColumn("imdb_rating")]
        public string? Rating { get; set; }

        [CsvColumn("imdb_votes")]
        public string? Votes { get; set; }

        [CsvColumn("poster_path")]
        public string? Thumbnail { get; set; }

        [CsvColumn("certification_us")]
        public string? Certification { get; set; }

    }
}
