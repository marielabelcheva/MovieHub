using Microsoft.AspNetCore.Http;
using MovieHub.Core.Models.CrewViewModels;
using MovieHub.Core.Models.GenreViewModels;
using MovieHub.Core.Models.ReviewViewModels;
using MovieHub.Infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.MovieViewModels
{
    public class MovieDataViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1888-01-01", "2100-12-31", ErrorMessage = "Release date must be between 1888 and 2100.")]
        public DateTime ReleaseDate { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 100 characters.")]
        public string? Title { get; set; }

        [MaxLength(500)]
        public string? Tagline { get; set; }

        [Required]
        [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 5000 characters.")]
        public string? Description { get; set; }

        [Required]
        [Range(5, 240, ErrorMessage = "Duration must be between 5 and 240 minutes.")]
        public int? Duration { get; set; }

        [Required]
        [StringLength(5, MinimumLength = 2, ErrorMessage = "Language must be between 2 and 5 characters.")]
        public string? OriginalLanguage { get; set; }

        [Required]
        public List<string> Countries { get; set; } = [];

        [Required]
        public List<string> ProductionCompanies { get; set; } = [];

        [Required]
        [Range(0, 10, ErrorMessage = "Average rating must be between 0 and 10.")]
        public double? Rating { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Votes must be a non-negative number.")]
        public int? Votes { get; set; }

        [Required]
        [Url(ErrorMessage = "Poster URL must be a valid URL.")]
        public string? PosterUrl { get; set; }

        [MaxLength(6, ErrorMessage = "Certification must be at most 6 characters.")]
        public string? Certification { get; set; }

        public IEnumerable<IFormFile>? ImageFiles { get; set; } = [];
        public IEnumerable<Image>? Images { get; set; } = [];
        public IEnumerable<CrewViewModel>? Crew { get; set; } = [];
        public IEnumerable<GenreViewModel>? Genres { get; set; } = [];
        public IEnumerable<ReviewMovieViewModel>? Reviews { get; set; } = [];

        /// <summary>
        /// Gets or sets the related movies, resent viewed items also maybe addded.
        /// </summary>
        //public IEnumerable<MovieViewModel>? Related { get; set; } = [];
    }
}
