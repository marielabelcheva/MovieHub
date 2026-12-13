using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieHub.Core.Models.ReviewViewModels
{
    public class ReviewMovieViewModel
    {
        public Guid? Id { get; set; }

        [Range(0, 10)]
        public int? Rate { get; set; }

        [MaxLength(5000)]
        public string? Content { get; set; }

        public Guid? MovieId { get; set; }

        public string? UserId { get; set; }

        public string? Username { get; set; }

        public string? UserPicture { get; set; }
    }
}
