using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.GenreConstraints;

namespace MovieHub.Infrastructure.Data.Entities
{
    internal class Genre
    {
        [Key]
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(GenreNameMaxLength)]
        public string? Name { get; set; }

        public ICollection<Movies_Genre> Movies { get; set; } = new HashSet<Movies_Genre>();
    }
}
