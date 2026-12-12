using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.CrewViewModels
{
    public class CrewViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(70)]
        [RegularExpression(@"^(?=.*[ \-])(?=(?:[^a-zA-Z]*[a-zA-Z]){4})(?=.*[a-zA-Z]{2,})[a-zA-Z\s\-'\.]+$",
            ErrorMessage = "Please enter a realistic actor name with at least 5 letters, a space or hyphen, and at least one word of 2+ letters.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public List<string> Jobs { get; set; } = [];

        public IFormFile? Image { get; set; }

        public string? ImageUrl { get; set; }

        public IEnumerable<CrewMoviesViewModel> CrewMovies { get; set; } = [];
    }
}
