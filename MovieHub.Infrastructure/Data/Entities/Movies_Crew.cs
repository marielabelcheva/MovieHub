using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MovieHub.Infrastructure.Data.Entities
{
    public class Movies_Crew
    {
        [ForeignKey(nameof(Movie))]
        public Guid? MovieId { get; set; }
        [Required]
        public Movie? Movie { get; set; }

        [ForeignKey(nameof(Crew))]
        public Guid? CrewId { get; set; }
        [Required]
        public Crew? Crew { get; set; }

        [Required]
        public string? CrewRole { get; set; }
    }
}
