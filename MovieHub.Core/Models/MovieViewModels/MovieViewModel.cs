using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.MovieViewModels
{
    public class MovieViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        public string? Title { get; set; }

        [Required]
        public double? Rating { get; set; }

        [Required]
        [Url(ErrorMessage = "Thumbnail URL must be a valid URL.")]
        public string? ThumbnailUrl { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }
    }
}
