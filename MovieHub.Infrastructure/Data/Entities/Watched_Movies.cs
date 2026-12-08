using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MovieHub.Infrastructure.Data.Entities
{
    internal class Watched_Movies
    {
        [ForeignKey(nameof(Movie))]
        public Guid? MovieId { get; set; }
        [Required]
        public Movie? Movie { get; set; }

        [ForeignKey(nameof(User))]
        public string? UserId { get; set; }
        [Required]
        public User? User { get; set; }
    }
}
