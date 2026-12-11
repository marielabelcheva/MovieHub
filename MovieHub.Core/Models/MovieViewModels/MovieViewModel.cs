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
        public string? ThumbnailUrl { get; set; }

        [Required]
        public DateTime? ReleaseDate { get; set; }
    }
}
