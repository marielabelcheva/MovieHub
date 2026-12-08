using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using static MovieHub.Infrastructure.Data.Constants.EntityConstraints.ReviewContsraints;

namespace MovieHub.Infrastructure.Data.Entities
{
    internal class Review
    {
        [Key]
        public Guid? Id { get; set; }

        [Range(RateMinValue, RateMaxValue)]
        public int? Rate { get; set; }

        [MaxLength(ContentMaxLength)]
        public string? Content { get; set; }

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
