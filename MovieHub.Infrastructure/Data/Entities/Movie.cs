using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ImageConstraints;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.MovieConstraints;

namespace MovieHub.Infrastructure.Data.Entities
{
    public class Movie
    {
        [Key]
        public Guid? Id { get; set; }

        [Required]
        public DateTime ReleaseDate { get; set; }

        [Required]
        [MaxLength(TitleMaxLength)]
        public string? Title { get; set; }

        [MaxLength(TaglineMaxLength)]
        public string? Tagline { get; set; }

        [Required]
        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        [Range(MinDurationInMinutes, MaxDurationInMinutes)]
        public int? DurationInMinutes { get; set; }

        [Required]
        [MaxLength(LanguageMaxLenth)]
        public string? OriginalLanguage { get; set; }

        [Required]
        public ICollection<string> Countries { get; set; } = new HashSet<string>();

        [Required]
        public ICollection<string> ProductionCompanies { get; set; } = new HashSet<string>();

        [Required]
        public double? AverageRanting { get; set; }

        [Required]
        public int? Votes { get; set; }

        [Required]
        [MaxLength(URLMaxLength)]
        public string? PosterUrl { get; set; }

        [MaxLength(MaxCertificationLength)]
        public string? Certification { get; set; }

        public ICollection<Image> Images { get; set; } = new HashSet<Image>();
        public ICollection<Movies_Genre> Genres { get; set; } = new HashSet<Movies_Genre>();
        public ICollection<Movies_Crew> Crews { get; set; } = new HashSet<Movies_Crew>();
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
        public ICollection<Watched_Movies> WatchedMovies { get; set; } = new HashSet<Watched_Movies>();
    }
}
