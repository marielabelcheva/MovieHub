using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.MovieViewModels
{
    public class EditMovieViewModel
    {
        public Guid? Id { get; set; }

        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "1/1/1900", "1/1/2100")]
        public DateTime ReleaseDate { get; set; }

        [MaxLength(500)]
        public string? Tagline { get; set; }

        [Required]
        [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 5000 characters.")]
        public string? Description { get; set; }

        [Required]
        [Url(ErrorMessage = "Poster URL must be a valid URL.")]
        public string? PosterUrl { get; set; }

        [MaxLength(6, ErrorMessage = "Certification must be at most 6 characters.")]
        public string? Certification { get; set; }

        public IEnumerable<IFormFile>? Images { get; set; } = [];
    }
}
