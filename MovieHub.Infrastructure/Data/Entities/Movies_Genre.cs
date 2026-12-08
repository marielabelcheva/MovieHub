using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MovieHub.Infrastructure.Data.Entities
{
    internal class Movies_Genre
    {
        [ForeignKey(nameof(Movie))]
        public Guid? MovieId { get; set; }
        [Required]
        public Movie? Movie { get; set; }

        [ForeignKey(nameof(Genre))]
        public Guid? GenreId { get; set; }
        [Required]
        public Genre? Genre { get; set; }
    }
}
