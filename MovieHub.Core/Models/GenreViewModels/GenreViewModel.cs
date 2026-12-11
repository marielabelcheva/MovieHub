using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.GenreViewModels
{
    public class GenreViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(20)]
        [RegularExpression(@"^(?=(?:[^a-zA-Z]*[a-zA-Z]){3})[a-zA-Z\s\-\.]+$",
            ErrorMessage = "Genre must contain at least 3 letters and only letters, spaces, hyphens, and dots.")]
        public string? Name { get; set; }
    }
}
