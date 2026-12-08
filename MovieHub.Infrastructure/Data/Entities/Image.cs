using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ImageConstraints;

namespace MovieHub.Infrastructure.Data.Entities
{
    internal class Image
    {
        [Key]
        public Guid? Id { get; set; }

        [Required]
        [MaxLength(URLMaxLength)]
        public string? URL { get; set; }

        [ForeignKey(nameof(Movie))]
        public Guid? MovieId { get; set; }
        [Required]
        public Movie? Movie { get; set; }
    }
}
