using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.CrewViewModels
{
    public class CrewMoviesViewModel
    {
        [Required]
        public string? Role { get; set; }

        [Required]
        public Guid? MovieId { get; set; }
        [Required]
        public string? MovieTitle { get; set; }
        [Required]
        [Url(ErrorMessage = "Thumbnail URL must be a valid URL.")]
        public string? ThumbnailUrl { get; set; }
        [Required]
        public double? Rating { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
    }
}
